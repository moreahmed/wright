<script lang="ts">
	import type RenderElement from '$lib/renderer/RenderElement';
	import type { ClassElement } from './ClassElement';
	import type { Signature } from '$lib/anatomy/types';
	import FunctionRow from '../function/FunctionRow.svelte';

	let { element }: { element: RenderElement } = $props();
	const entity = $derived(element as ClassElement);
	const isMethod = (member: Signature) =>
		['function', 'method', 'constructor', 'destructor'].includes(member.type);
	const attributes = $derived(entity.signature.internals.filter((member) => !isMethod(member)));
	const methods = $derived(entity.methods);

	function visibility(member: Signature): { symbol: string; label: string } {
		if (member.modifiers.includes('private')) return { symbol: '?', label: 'Private' };
		if (member.modifiers.includes('protected')) return { symbol: '#', label: 'Protected' };
		if (member.modifiers.includes('public')) return { symbol: '+', label: 'Public' };
		return { symbol: '~', label: 'Default visibility' };
	}
</script>

{#snippet members(signatures: Signature[], depth = 0)}
	{#each signatures as member, index (index)}
		{@const access = visibility(member)}
		<li>
			<div
				class="member"
				style:padding-left={`${depth * 12}px`}
				title={[...member.modifiers, member.name, member.datatype]
					.filter(Boolean)
					.join(' ')}
			>
				<span class="visibility" aria-label={access.label}>{access.symbol}</span>
				<span class="name"
					>{member.name}{isMethod(member) && !member.name.includes('(') ? '()' : ''}</span
				>
				{#if member.datatype}<span class="datatype" title={member.datatype}
						>{member.datatype}</span
					>{/if}
			</div>
			{#if member.internals.length}
				<ul class="member-list">{@render members(member.internals, depth + 1)}</ul>
			{/if}
		</li>
	{/each}
{/snippet}

<article
	class="entity"
	data-element-id={entity.id}
	style:left={`${entity.position.x}px`}
	style:top={`${entity.position.y}px`}
	style:z-index={entity.zIndex}
	aria-label={`${entity.signature.type} ${entity.signature.name}`}
>
	<header>
		<div class="eyebrow">{entity.signature.type}</div>
		<h2 title={entity.signature.name}>{entity.signature.name}</h2>
		{#if entity.scope}<p class="scope" title={entity.scope}>{entity.scope}</p>{/if}
	</header>
	<section aria-label="Attributes">
		<h3>Attributes <span class="count">{attributes.length}</span></h3>
		{#if attributes.length}
			<ul class="member-list">{@render members(attributes)}</ul>
		{:else}
			<p class="empty">No attributes</p>
		{/if}
	</section>
	<section aria-label="Methods">
		<h3>Methods <span class="count">{methods.length}</span></h3>
		{#if methods.length}
			<ul class="member-list">
				{#each methods as method (method.id)}
					{@const access = visibility(method.signature)}
					<li class="member">
						<span class="visibility" aria-label={access.label}>{access.symbol}</span>
						<FunctionRow element={method} />
					</li>
				{/each}
			</ul>
		{:else}
			<p class="empty">No methods</p>
		{/if}
	</section>
</article>

<style>
	.entity {
		position: absolute;
		box-sizing: border-box;
		width: 320px;
		padding: 0 20px 0 25px;
		border: 1.5px solid var(--border-strong);
		border-radius: 18px;
		background: var(--surface-raised);
		color: var(--content-strong);
		box-shadow: 0 4px 12px rgb(0 0 0 / 6%);
	}
	.entity::before {
		content: '';
		position: absolute;
		inset: 14px auto 14px -4px;
		width: 7px;
		border-radius: 7px;
		background: var(--accent-default);
	}
	.entity:focus-visible {
		outline: 3px solid var(--accent-strong);
		outline-offset: 4px;
	}
	header {
		padding: 20px 0 16px;
	}
	.eyebrow {
		color: var(--accent-strong);
		font-size: 11px;
		font-weight: 700;
		line-height: 16px;
		letter-spacing: 0.06em;
		text-transform: uppercase;
	}
	h2 {
		margin: 8px 0 0;
		font-size: 24px;
		font-weight: 600;
		line-height: 30px;
		letter-spacing: -0.025em;
	}
	h2,
	.eyebrow,
	.scope {
		overflow: hidden;
		white-space: nowrap;
		text-overflow: ellipsis;
	}
	.scope {
		margin: 4px 0 0;
		color: var(--content-muted);
		font-size: 11px;
		line-height: 16px;
	}
	section {
		padding: 16px 0;
		border-top: 1px solid var(--border-default);
	}
	h3 {
		display: flex;
		align-items: center;
		gap: 8px;
		margin: 0 0 8px;
		color: var(--content-muted);
		font-size: 10px;
		font-weight: 600;
		line-height: 16px;
		letter-spacing: 0.05em;
		text-transform: uppercase;
	}
	.count {
		font-size: 10px;
		font-weight: 400;
		font-variant-numeric: tabular-nums;
	}
	.member-list {
		margin: 0;
		padding: 0;
		list-style: none;
	}
	.member {
		display: flex;
		align-items: center;
		gap: 6px;
		min-width: 0;
		height: 32px;
		font-size: 13px;
		line-height: 20px;
		white-space: nowrap;
	}
	.visibility {
		flex: 0 0 12px;
		color: var(--content-default);
		font-family: ui-monospace, monospace;
		text-align: center;
	}
	.name {
		flex: 1 1 0;
		min-width: 0;
		font-weight: 500;
		overflow: hidden;
		text-overflow: ellipsis;
	}
	.datatype {
		flex: 0 1 auto;
		max-width: 44%;
		min-width: 0;
		margin-left: 10px;
		color: var(--content-muted);
		overflow: hidden;
		text-align: right;
		text-overflow: ellipsis;
	}
	.empty {
		margin: 0;
		color: var(--content-muted);
		font-size: 12px;
		font-style: italic;
		line-height: 32px;
	}
</style>
