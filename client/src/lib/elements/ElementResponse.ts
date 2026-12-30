import type IElement from './interfaces/IElement';

export type ElementResponse = IElement & {
	type: string;
	domainDrawData: unknown;
	entity: {
		id: string;
		type: string;
		metadata: unknown;
	};
};
