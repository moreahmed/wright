import { afterEach, describe, expect, it, vi } from 'vitest';
import { parseSource, type Signature } from './parser';
import { toEntityElements } from './EntityElement';

afterEach(() => vi.unstubAllGlobals());

export function signature(overrides: Partial<Signature> = {}): Signature {
	return {
		name: 'Account',
		type: 'class',
		datatype: '',
		modifiers: [],
		internals: [],
		symbolPath: [],
		canReadCode: false,
		...overrides
	};
}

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

describe('entity diagram layout', () => {
	it('unwraps namespaces, preserves nested members, and gives duplicate names distinct IDs', () => {
		const member = signature({ name: 'balance', type: 'field', datatype: 'int' });
		const elements = toEntityElements({
			path: '',
			signatures: [
				signature({
					type: 'app',
					name: 'Bank',
					internals: [signature({ internals: [member] }), signature()]
				})
			]
		});
		expect(elements).toHaveLength(2);
		expect(elements[0].scope).toBe('Bank');
		expect(elements[0].signature.internals).toEqual([member]);
		expect(elements[0].id).not.toBe(elements[1].id);
	});

	it('places subsequent cards below tall nested signatures', () => {
		const tall = signature({ internals: Array.from({ length: 20 }, () => signature()) });
		const elements = toEntityElements({ path: '', signatures: [tall, tall, signature()] });
		expect(elements[2].position.y).toBeGreaterThan(32 + 20 * 28);
		expect(toEntityElements({ path: '', signatures: [] })).toEqual([]);
	});
});
