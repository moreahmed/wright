import type { AxiosInstance } from 'axios';
import type RenderElement from '$lib/renderer/RenderElement';
import type { IElementSource } from '$lib/renderer/IElementSource';
import type { ElementResponse } from '$lib/elements/ElementResponse';
import type IElementMapperFactory from '$lib/elements/interfaces/IElementMapperFactory';

export default class EditorService implements IElementSource {
	private api: AxiosInstance;
	private mapperFactory: IElementMapperFactory<ElementResponse>;

	constructor(api: AxiosInstance, mapperFactory: IElementMapperFactory<ElementResponse>) {
		this.api = api;
		this.mapperFactory = mapperFactory;
	}

	async getElements(): Promise<RenderElement[]> {
		const response = await this.api.get<ElementResponse[]>('editor/elements');
		return response.data.map((e: ElementResponse) => {
			const mapper = this.mapperFactory.createMapper(e.type);
			return mapper.toElement(e);
		});
	}
}
