import type RenderElement from '$lib/renderer/RenderElement';

export default interface IElementMapper<T> {
	name(): string;
	toElement(data: T): RenderElement;
}
