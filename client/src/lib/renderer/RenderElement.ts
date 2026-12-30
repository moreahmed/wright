import type IElement from '$lib/elements/interfaces/IElement';

export type ElementPosition = IElement['position'];

export type RenderElementOptions = IElement;

export default abstract class RenderElement implements IElement {
	abstract readonly type: string;

	readonly id: string;
	position: ElementPosition;
	zIndex: number;

	abstract readonly flags: number;

	constructor(options: RenderElementOptions) {
		this.id = options.id;
		this.position = options.position;
		this.zIndex = options.zIndex;
	}
}
