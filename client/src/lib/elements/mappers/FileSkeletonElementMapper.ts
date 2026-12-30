import type { FileSkeleton, Signature } from '$lib/anatomy/types';
import { ClassElement } from '../class/ClassElement';

export function memberCount(signature: Signature): number {
	return signature.internals.reduce((count, member) => count + 1 + memberCount(member), 0);
}

export function toEntityElements(file: FileSkeleton): ClassElement[] {
	const elements: ClassElement[] = [];
	const columnBottoms = [32, 32];
	function visit(signatures: Signature[], scope: string) {
		for (const signature of signatures) {
			if (signature.type === 'app') {
				visit(signature.internals, [scope, signature.name].filter(Boolean).join('::'));
				continue;
			}
			const column = columnBottoms[0] <= columnBottoms[1] ? 0 : 1;
			elements.push(
				new ClassElement(`signature-${elements.length}`, signature, scope, {
					x: 32 + column * 352,
					y: columnBottoms[column]
				})
			);
			columnBottoms[column] += 260 + memberCount(signature) * 32;
		}
	}
	visit(file.signatures, '');
	return elements;
}
