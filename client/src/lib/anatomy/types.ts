export interface Signature {
	name: string;
	type: string;
	datatype: string;
	modifiers: string[];
	internals: Signature[];
	symbolPath: string[];
	canReadCode: boolean;
}

export interface FileSkeleton {
	path: string;
	signatures: Signature[];
}
