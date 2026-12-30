import RenderElement from '$lib/whiteboard/renderer/RenderElement';
import type { FileSkeleton, Signature } from './parser';

export class EntityElement extends RenderElement {
	readonly type = 'parser-entity';
	readonly flags = 0;

	constructor(
		id: string,
		public readonly signature: Signature,
		public readonly scope: string,
		position: { x: number; y: number }
	) {
		super({ id, position, zIndex: 1 });
	}
}

export function memberCount(signature: Signature): number {
	return signature.internals.reduce((count, member) => count + 1 + memberCount(member), 0);
}

export function toEntityElements(file: FileSkeleton): EntityElement[] {
	const elements: EntityElement[] = [];
	const columnBottoms = [32, 32];
	function visit(signatures: Signature[], scope: string) {
		for (const signature of signatures) {
			if (signature.type === 'app') {
				visit(signature.internals, [scope, signature.name].filter(Boolean).join('::'));
				continue;
			}
			const column = columnBottoms[0] <= columnBottoms[1] ? 0 : 1;
			elements.push(
				new EntityElement(`signature-${elements.length}`, signature, scope, {
					x: 32 + column * 352,
					y: columnBottoms[column]
				})
			);
			columnBottoms[column] += 116 + Math.max(1, memberCount(signature)) * 28;
		}
	}
	visit(file.signatures, '');
	return elements;
}
