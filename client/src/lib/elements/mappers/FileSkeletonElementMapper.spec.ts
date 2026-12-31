import { describe, expect, it } from 'vitest';
import type { Signature } from '$lib/anatomy/types';
import { toEntityElements } from './FileSkeletonElementMapper';
import { ClassElement } from '../class/ClassElement';
import { FunctionElement } from '../function/FunctionElement';
import SignatureElementFactory from '../factories/SignatureElementFactory';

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
	it('keeps class methods inside the class and maps free functions independently', () => {
		const parameter = signature({ name: 'amount', type: 'parameter', datatype: 'int' });
		const method = signature({ name: 'deposit', type: 'function', internals: [parameter] });
		const elements = toEntityElements({
			path: '',
			signatures: [
				signature({ internals: [method] }),
				signature({ name: 'main', type: 'function' })
			]
		});
		expect(elements).toHaveLength(2);
		expect(elements[0]).toBeInstanceOf(ClassElement);
		const owner = elements[0] as ClassElement;
		expect(owner.methods).toHaveLength(1);
		expect(owner.methods[0]).toBeInstanceOf(FunctionElement);
		expect(owner.methods[0].parentId).toBe(owner.id);
		expect(owner.methods[0].scope).toBe('Account');
		expect(owner.methods[0].displayName).toBe('deposit(int amount)');
		expect(elements[1]).toBeInstanceOf(FunctionElement);
		expect((elements[1] as FunctionElement).parentId).toBeUndefined();
	});

	it('supports registered signature types without changing the file mapper', () => {
		const factory = new SignatureElementFactory().register(
			'custom',
			(id, member, scope, position) => new FunctionElement(id, member, scope, position)
		);
		const elements = toEntityElements(
			{
				path: '',
				signatures: [
					signature({
						type: 'namespace',
						name: 'Bank',
						internals: [signature({ type: 'custom' })]
					}),
					signature({ type: 'unsupported' })
				]
			},
			factory
		);
		expect(elements).toHaveLength(1);
		expect(elements[0]).toBeInstanceOf(FunctionElement);
		expect(elements[0].scope).toBe('Bank');
	});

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
