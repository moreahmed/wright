import type RenderElement from './RenderElement';

export interface IElementSource {
	getElements(): Promise<RenderElement[]>;
}
