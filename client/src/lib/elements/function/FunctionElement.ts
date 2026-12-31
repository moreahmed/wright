import SignatureElement from '../SignatureElement';
import type { Signature } from '$lib/anatomy/types';
import type { ElementPosition } from '$lib/renderer/RenderElement';

export const functionTypes = ['function', 'method', 'constructor', 'destructor'];

export class FunctionElement extends SignatureElement {
	readonly type = 'function';
	constructor(
		id: string,
		signature: Signature,
		scope: string,
		position: ElementPosition,
		public readonly parentId?: string
	) {
		super(id, signature, scope, position);
	}

	get displayName(): string {
		if (this.signature.name.includes('(')) return this.signature.name;
		const parameters = this.signature.internals
			.filter((member) => member.type === 'parameter')
			.map((member) => [member.datatype, member.name].filter(Boolean).join(' '));
		return `${this.signature.name}(${parameters.join(', ')})`;
	}

	get parameters(): Signature[] {
		return this.signature.internals.filter((member) => member.type === 'parameter');
	}
}
