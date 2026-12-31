import type { FileSkeleton, Signature } from '$lib/anatomy/types';
import type SignatureElement from '../SignatureElement';
import {
	createSignatureElementFactory,
	type default as SignatureElementFactory
} from '../factories/SignatureElementFactory';

export function memberCount(signature: Signature): number {
	return signature.internals.reduce((count, member) => count + 1 + memberCount(member), 0);
}

export function toEntityElements(
	file: FileSkeleton,
	factory: SignatureElementFactory = createSignatureElementFactory()
): SignatureElement[] {
	const elements: SignatureElement[] = [];
	const columnBottoms = [32, 32];
	function visit(signatures: Signature[], scope: string) {
		for (const signature of signatures) {
			if (['app', 'namespace'].includes(signature.type)) {
				visit(signature.internals, [scope, signature.name].filter(Boolean).join('::'));
				continue;
			}
			const column = columnBottoms[0] <= columnBottoms[1] ? 0 : 1;
			const element = factory.create(`signature-${elements.length}`, signature, scope, {
				x: 32 + column * 352,
				y: columnBottoms[column]
			});
			if (!element) continue;
			elements.push(element);
			columnBottoms[column] += 260 + memberCount(signature) * 32;
		}
	}
	visit(file.signatures, '');
	return elements;
}
