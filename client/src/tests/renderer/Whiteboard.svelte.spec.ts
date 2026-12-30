import { page } from 'vitest/browser';
import { describe, expect, it, vi } from 'vitest';
import { render } from 'vitest-browser-svelte';
import MockElement from './__mocks__/MockElement.svelte';
import type { IElementSource } from '$lib/renderer/IElementSource';
import RenderElement from '$lib/renderer/RenderElement';
import ElementComponentFactory from '$lib/renderer/ElementComponentFactory.svelte';
import { ElementStore } from '$lib/renderer/ElementStore.svelte';
import Whiteboard from '$lib/renderer/Renderer.svelte';

class TestElement extends RenderElement {
	readonly type = 'note';
	readonly flags = 0;

	constructor() {
		super({
			id: 'note-1',
			position: { x: 0, y: 0 },
			zIndex: 0
		});
	}
}

describe('Whiteboard', () => {
	it('fetches browser data and renders registered element components', async () => {
		const service: IElementSource = {
			getElements: vi.fn(async () => [new TestElement()])
		};
		render(Whiteboard, {
			store: new ElementStore(service),
			factory: new ElementComponentFactory({ note: MockElement })
		});

		await expect.element(page.getByTestId('whiteboard')).toBeInTheDocument();
		await expect.element(page.getByTestId('background-grid')).toBeInTheDocument();
		await expect
			.element(page.getByTestId('background-grid'))
			.toHaveStyle({ position: 'absolute' });
		await expect.element(page.getByTestId('mock-element')).toHaveTextContent('note-1:note');
		expect(service.getElements).toHaveBeenCalledOnce();
	});
});
