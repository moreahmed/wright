<script lang="ts">
	import type RenderElement from '$lib/whiteboard/renderer/RenderElement';
	import { EntityElement } from './EntityElement';
	import type { Signature } from './parser';

	let { element }: { element: RenderElement } = $props();
	const entity = $derived(element as EntityElement);
</script>

{#snippet members(signatures: Signature[], depth = 0)}
	{#each signatures as member, index (index)}
		<div
			class="member"
			style:padding-left={`${16 + depth * 14}px`}
			title={[...member.modifiers, member.type, member.name, member.datatype]
				.filter(Boolean)
				.join(' ')}
		>
			<span class="kind">{member.type}</span>
			<span class="name">{member.name}{member.type === 'function' ? '()' : ''}</span>
			{#if member.datatype}<span class="datatype">: {member.datatype}</span>{/if}
		</div>
		{@render members(member.internals, depth + 1)}
	{/each}
{/snippet}

<article
	class="entity ui-card"
	data-element-id={entity.id}
	style:left={`${entity.position.x}px`}
	style:top={`${entity.position.y}px`}
	style:z-index={entity.zIndex}
	aria-label={`${entity.signature.type} ${entity.signature.name}`}
>
	<header>
		<div class="ui-overline">
			{entity.signature.type}{entity.scope ? ` · ${entity.scope}` : ''}
		</div>
		<h2 class="ui-title" title={entity.signature.name}>{entity.signature.name}</h2>
	</header>
	<div class="members">
		{#if entity.signature.internals.length}
			{@render members(entity.signature.internals)}
		{:else}
			<p class="empty ui-caption">No members</p>
		{/if}
	</div>
</article>

<style>
	.entity {
		position: absolute;
		width: 320px;
	}
	header {
		padding: 14px 16px;
		border-bottom: 1px solid var(--border-default);
		background: var(--accent-soft);
	}
	h2,
	.ui-overline {
		overflow: hidden;
		white-space: nowrap;
		text-overflow: ellipsis;
	}
	.members {
		padding: 8px 0;
	}
	.member {
		display: flex;
		align-items: center;
		gap: 6px;
		height: 28px;
		padding-right: 16px;
		font:
			12px ui-monospace,
			monospace;
		white-space: nowrap;
	}
	.kind {
		color: var(--content-muted);
		font-size: 10px;
	}
	.name {
		overflow: hidden;
		text-overflow: ellipsis;
	}
	.datatype {
		color: var(--accent-strong);
		overflow: hidden;
		text-overflow: ellipsis;
	}
	.empty {
		height: 28px;
		padding: 4px 16px;
	}
</style>
