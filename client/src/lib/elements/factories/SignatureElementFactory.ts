import type { Signature } from '$lib/anatomy/types';
import type { ElementPosition } from '$lib/renderer/RenderElement';
import type SignatureElement from '../SignatureElement';
import { ClassElement } from '../class/ClassElement';
import { FunctionElement, functionTypes } from '../function/FunctionElement';

type Builder = (
	id: string,
	signature: Signature,
	scope: string,
	position: ElementPosition
) => SignatureElement;

export default class SignatureElementFactory {
	private readonly builders = new Map<string, Builder>();

	register(type: string, builder: Builder): this {
		this.builders.set(type, builder);
		return this;
	}

	create(
		id: string,
		signature: Signature,
		scope: string,
		position: ElementPosition
	): SignatureElement | undefined {
		return this.builders.get(signature.type)?.(id, signature, scope, position);
	}
}

export function createSignatureElementFactory(): SignatureElementFactory {
	const factory = new SignatureElementFactory();
	for (const type of ['class', 'struct', 'union', 'interface']) {
		factory.register(
			type,
			(id, signature, scope, position) =>
				new ClassElement(
					id,
					signature,
					scope,
					position,
					signature.internals
						.filter((member) => functionTypes.includes(member.type))
						.map(
							(member, index) =>
								new FunctionElement(
									`${id}-method-${index}`,
									member,
									[scope, signature.name].filter(Boolean).join('::'),
									{ x: 0, y: 0 },
									id
								)
						)
				)
		);
	}
	for (const type of functionTypes) {
		factory.register(
			type,
			(id, signature, scope, position) => new FunctionElement(id, signature, scope, position)
		);
	}
	return factory;
}
