import { afterEach, describe, expect, it, vi } from 'vitest';
import { parseSource } from './parser';

afterEach(() => vi.unstubAllGlobals());

describe('parser API', () => {
	it('posts unmodified source as text with an encoded language key', async () => {
		const file = { path: '', signatures: [] };
		const fetcher = vi.fn().mockResolvedValue(Response.json(file));
		vi.stubGlobal('fetch', fetcher);
		await expect(parseSource('class A {};\n', 'C++')).resolves.toEqual(file);
		expect(fetcher).toHaveBeenCalledWith(
			expect.stringMatching(/\/anatomy\/file\/parse\?language=C%2B%2B$/),
			{
				method: 'POST',
				headers: { 'Content-Type': 'text/plain; charset=utf-8' },
				body: 'class A {};\n'
			}
		);
	});

	it('surfaces the backend parser error', async () => {
		vi.stubGlobal(
			'fetch',
			vi
				.fn()
				.mockResolvedValue(
					Response.json({ error: 'Source code contains syntax errors.' }, { status: 400 })
				)
		);
		await expect(parseSource('class {', 'CPP')).rejects.toThrow(
			'Source code contains syntax errors.'
		);
	});

	it('handles non-JSON server failures', async () => {
		vi.stubGlobal(
			'fetch',
			vi.fn().mockResolvedValue(new Response('Unavailable', { status: 503 }))
		);
		await expect(parseSource('class A {};', 'CPP')).rejects.toThrow('Parsing failed (503).');
	});
});
