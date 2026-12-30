import { describe, expect, it } from 'vitest';
import type { Signature } from '$lib/anatomy/types';
import { toEntityElements } from './FileSkeletonElementMapper';

function signature(overrides: Partial<Signature> = {}): Signature {
	return {
		name: 'Account',
		type: 'class',
		datatype: '',
		modifiers: [],
		internals: [],
		symbolPath: [],
		canReadCode: false,
		...overrides
	};
}

describe('entity diagram layout', () => {
	it('unwraps namespaces, preserves nested members, and gives duplicate names distinct IDs', () => {
		const member = signature({ name: 'balance', type: 'field', datatype: 'int' });
		const elements = toEntityElements({
			path: '',
			signatures: [
				signature({
					type: 'app',
					name: 'Bank',
					internals: [signature({ internals: [member] }), signature()]
				})
			]
		});
		expect(elements).toHaveLength(2);
		expect(elements[0].scope).toBe('Bank');
		expect(elements[0].signature.internals).toEqual([member]);
		expect(elements[0].id).not.toBe(elements[1].id);
	});

	it('places subsequent cards below tall nested signatures', () => {
		const tall = signature({ internals: Array.from({ length: 20 }, () => signature()) });
		const elements = toEntityElements({ path: '', signatures: [tall, tall, signature()] });
		expect(elements[2].position.y).toBeGreaterThan(32 + 20 * 28);
		expect(toEntityElements({ path: '', signatures: [] })).toEqual([]);
	});
});
