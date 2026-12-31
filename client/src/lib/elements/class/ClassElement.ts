import SignatureElement from '../SignatureElement';
import type { FunctionElement } from '../function/FunctionElement';
import type { Signature } from '$lib/anatomy/types';

export class ClassElement extends SignatureElement {
	readonly type = 'class';

	constructor(
		id: string,
		signature: Signature,
		scope: string,
		position: { x: number; y: number },
		public readonly methods: FunctionElement[] = []
	) {
		super(id, signature, scope, position);
	}
}
