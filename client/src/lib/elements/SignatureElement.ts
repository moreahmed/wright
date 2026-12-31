import type { Signature } from '$lib/anatomy/types';
import RenderElement, { type ElementPosition } from '$lib/renderer/RenderElement';

export default abstract class SignatureElement extends RenderElement {
	readonly flags = 0;
	constructor(
		id: string,
		public readonly signature: Signature,
		public readonly scope: string,
		position: ElementPosition
	) {
		super({ id, position, zIndex: 1 });
	}
}
