import { page } from 'vitest/browser';
import { afterEach, expect, it, vi } from 'vitest';
import { render } from 'vitest-browser-svelte';
import Sandbox from '../../routes/sandbox/+page.svelte';

afterEach(() => vi.unstubAllGlobals());

function file(name: string) {
	return {
		path: '',
		signatures: [
			{
				name,
				type: 'class',
				datatype: '',
				modifiers: [],
				symbolPath: [name],
				canReadCode: false,
				internals: []
			}
		]
	};
}

it('parses the initial example and subsequent edits automatically', async () => {
	const fetcher = vi
		.fn()
		.mockImplementation((_url, options) =>
			Promise.resolve(
				Response.json(file(options.body.includes('Updated') ? 'Updated' : 'Account'))
			)
		);
	vi.stubGlobal('fetch', fetcher);
	render(Sandbox);
	await expect.element(page.getByRole('article', { name: 'class Account' })).toBeVisible();
	expect(fetcher).toHaveBeenCalledWith(
		expect.stringContaining('/anatomy/file/parse?language=CPP'),
		expect.objectContaining({
			method: 'POST',
			body: expect.stringContaining('class Account'),
			signal: expect.any(AbortSignal)
		})
	);
	await page.getByRole('textbox', { name: 'Editor', exact: true }).fill('class Updated {};');
	await expect.element(page.getByRole('article', { name: 'class Updated' })).toBeVisible();
	await expect.element(page.getByRole('status')).toHaveTextContent('1 entity translated');
});

it('debounces rapid edits and parses language changes', async () => {
	const fetcher = vi
		.fn()
		.mockImplementation(() => Promise.resolve(Response.json(file('Account'))));
	vi.stubGlobal('fetch', fetcher);
	render(Sandbox);
	await expect.element(page.getByRole('article', { name: 'class Account' })).toBeVisible();
	fetcher.mockClear();
	const editor = page.getByRole('textbox', { name: 'Editor', exact: true });
	await editor.fill('class A {};');
	await editor.fill('class B {};');
	await editor.fill('class Final {};');
	await expect.poll(() => fetcher.mock.calls.length).toBe(1);
	expect(fetcher.mock.calls[0][1].body).toBe('class Final {};');
	await page.getByRole('combobox', { name: 'Parser language' }).fill('NEW');
	await expect.poll(() => fetcher.mock.calls.length).toBe(2);
	expect(fetcher.mock.calls[1][0]).toContain('language=NEW');
});

it('keeps the last diagram on errors and recovers after editing', async () => {
	const fetcher = vi
		.fn()
		.mockImplementation((_url, options) =>
			Promise.resolve(
				options.body === 'class {'
					? Response.json(
							{ error: 'Source code contains syntax errors.' },
							{ status: 400 }
						)
					: Response.json(file('Account'))
			)
		);
	vi.stubGlobal('fetch', fetcher);
	render(Sandbox);
	await expect.element(page.getByRole('article', { name: 'class Account' })).toBeVisible();
	const editor = page.getByRole('textbox', { name: 'Editor', exact: true });
	await editor.fill('class {');
	await expect
		.element(page.getByRole('alert'))
		.toHaveTextContent('Source code contains syntax errors.');
	await expect.element(page.getByRole('article', { name: 'class Account' })).toBeVisible();
	await editor.fill('class Account {};');
	await expect.element(page.getByRole('status')).toHaveTextContent('1 entity translated');
	await expect.element(page.getByRole('alert')).not.toBeInTheDocument();
});

it('aborts obsolete requests, ignores late responses, and clears empty input', async () => {
	let resolveOld!: (response: Response) => void;
	let oldSignal!: AbortSignal;
	const fetcher = vi.fn().mockImplementation((_url, options) => {
		if (options.body === 'class Old {};') {
			oldSignal = options.signal;
			return new Promise<Response>((resolve) => {
				resolveOld = resolve;
			});
		}
		return Promise.resolve(
			Response.json(file(options.body.includes('Updated') ? 'Updated' : 'Account'))
		);
	});
	vi.stubGlobal('fetch', fetcher);
	const screen = render(Sandbox);
	await expect.element(page.getByRole('article', { name: 'class Account' })).toBeVisible();
	const editor = page.getByRole('textbox', { name: 'Editor', exact: true });
	await editor.fill('class Old {};');
	await expect.poll(() => oldSignal).toBeDefined();
	await editor.fill('class Updated {};');
	await expect.poll(() => oldSignal.aborted).toBe(true);
	await expect.element(page.getByRole('article', { name: 'class Updated' })).toBeVisible();
	resolveOld(Response.json(file('Old')));
	await fetcher.mock.results[1].value;
	await expect.element(page.getByRole('article', { name: 'class Updated' })).toBeVisible();
	await expect.element(page.getByRole('article', { name: 'class Old' })).not.toBeInTheDocument();
	fetcher.mockClear();
	await editor.fill('');
	await expect
		.element(page.getByRole('article', { name: 'class Updated' }))
		.not.toBeInTheDocument();
	await screen.unmount();
	expect(fetcher).not.toHaveBeenCalled();
});
