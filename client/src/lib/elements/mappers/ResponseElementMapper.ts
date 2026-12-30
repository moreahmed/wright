import type { ElementResponse } from '$lib/elements/ElementResponse';
import type { RenderElementOptions } from '$lib/renderer/RenderElement';
import type RenderElement from '$lib/renderer/RenderElement';
import type IElementMapper from '../interfaces/IElementMapper';

export default abstract class ResponseElementMapper<
	MTD
> implements IElementMapper<ElementResponse> {
	abstract name(): string;

	toElement(data: ElementResponse): RenderElement {
		const baseOptions: RenderElementOptions = {
			id: data.id,
			position: data.position,
			zIndex: data.zIndex
		};

		return this.build(baseOptions, data.entity.metadata as MTD);
	}

	abstract build(baseOptions: RenderElementOptions, metadata: MTD): RenderElement;
}
