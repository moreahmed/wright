import RenderElement from '$lib/renderer/RenderElement';
import type { Signature } from '$lib/anatomy/types';

export class ClassElement extends RenderElement {
	readonly type = 'class';
	readonly flags = 0;

	constructor(
		id: string,
		public readonly signature: Signature,
		public readonly scope: string,
		position: { x: number; y: number }
	) {
		super({ id, position, zIndex: 1 });
	}
}
