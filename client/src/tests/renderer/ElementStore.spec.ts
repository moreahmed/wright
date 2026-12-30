import { BACKGROUND_GRID_ID } from '$lib/elements/background/BackgroundGrid';
import { ElementStore } from '$lib/renderer/ElementStore.svelte';
import type { IElementSource } from '$lib/renderer/IElementSource';
import RenderElement from '$lib/renderer/RenderElement';
import { RenderFlags } from '$lib/renderer/RenderFlags';
import { describe, expect, it, vi } from 'vitest';

class TestElement extends RenderElement {
	readonly type = 'note';
	readonly flags = 0;

	constructor(id: string) {
		super({
			id,
			position: { x: 0, y: 0 },
			zIndex: 0
		});
	}
}

describe('ElementStore', () => {
	it('keeps the fixed background grid while fetching and adding elements', async () => {
		const element = new TestElement('element-1');
		const fromService = new TestElement('from-service');
		const service: IElementSource = {
			getElements: vi.fn(async () => [fromService])
		};
		const store = new ElementStore(service);

		expect(store.rawElements).toMatchObject([
			{ id: BACKGROUND_GRID_ID, flags: RenderFlags.FIXED }
		]);
		await store.load();
		expect(store.elements).toEqual([
			expect.objectContaining({ id: BACKGROUND_GRID_ID, flags: RenderFlags.FIXED }),
			fromService
		]);
		store.add(element);
		store.add([new TestElement('second')]);
		store.add(new TestElement(BACKGROUND_GRID_ID));

		expect(service.getElements).toHaveBeenCalledOnce();
		expect(store.rawElements.map(({ id }) => id)).toEqual([
			BACKGROUND_GRID_ID,
			'from-service',
			'element-1',
			'second'
		]);
	});
});
