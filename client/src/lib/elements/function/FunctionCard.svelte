<script lang="ts">
	import type RenderElement from '$lib/renderer/RenderElement';
	import type { FunctionElement } from './FunctionElement';
	import FunctionIcon from './FunctionIcon.svelte';
	let { element }: { element: RenderElement } = $props();
	const entity = $derived(element as FunctionElement);
</script>

<article
	data-element-id={entity.id}
	aria-label={`function ${entity.signature.name}`}
	style:left={`${entity.position.x}px`}
	style:top={`${entity.position.y}px`}
	style:z-index={entity.zIndex}
>
	<header>
		<FunctionIcon />
		<div class="heading">
			<p class="label">Method</p>
			<h2 title={entity.displayName}>{entity.signature.name}</h2>
			{#if entity.scope}<p class="scope" title={entity.scope}>{entity.scope}</p>{/if}
		</div>
	</header>
	<section aria-label="Parameters">
		<h3 class="label">Parameters</h3>
		{#if entity.parameters.length}
			<dl>
				{#each entity.parameters as parameter, index (index)}
					<div class="parameter">
						<dt title={parameter.name}>{parameter.name || 'Unnamed'}</dt>
						<dd title={parameter.datatype}>{parameter.datatype || 'Unknown'}</dd>
					</div>
				{/each}
			</dl>
		{:else}
			<p class="empty">No parameters</p>
		{/if}
	</section>
	<footer aria-label="Return type">
		<span class="label">Returns</span>
		<strong title={entity.signature.datatype}>{entity.signature.datatype || 'Unknown'}</strong>
	</footer>
</article>

<style>
	article {
		position: absolute;
		box-sizing: border-box;
		width: 320px;
		padding: 18px 18px 14px;
		border: 1px solid var(--border-default);
		border-radius: 16px;
		background: var(--surface-raised);
		color: var(--content-strong);
		box-shadow: 0 2px 5px rgb(0 0 0 / 3%);
	}
	header {
		display: flex;
		align-items: flex-start;
		gap: 14px;
		padding-bottom: 14px;
		border-bottom: 1px solid var(--border-default);
	}
	.heading {
		min-width: 0;
		flex: 1;
	}
	.label {
		margin: 0;
		color: var(--content-muted);
		font-size: 10px;
		font-weight: 600;
		line-height: 16px;
		text-transform: uppercase;
	}
	h2 {
		margin: 6px 0 0;
		font-size: 18px;
		font-weight: 600;
		line-height: 24px;
		letter-spacing: -0.02em;
		overflow-wrap: anywhere;
	}
	.scope {
		margin: 4px 0 0;
		font-size: 10px;
		color: var(--content-muted);
		overflow: hidden;
		white-space: nowrap;
		text-overflow: ellipsis;
	}
	section {
		padding: 16px 0 12px;
	}
	dl {
		margin: 8px 0 0;
	}
	.parameter {
		display: flex;
		justify-content: space-between;
		align-items: baseline;
		gap: 16px;
		min-height: 28px;
		font-size: 13px;
		line-height: 20px;
	}
	dt {
		min-width: 0;
		overflow-wrap: anywhere;
	}
	dd {
		margin: 0;
		max-width: 55%;
		color: var(--content-muted);
		text-align: right;
		overflow-wrap: anywhere;
	}
	.empty {
		margin: 8px 0 0;
		color: var(--content-muted);
		font-size: 12px;
		line-height: 20px;
	}
	footer {
		display: flex;
		justify-content: space-between;
		align-items: center;
		gap: 16px;
		padding: 8px 12px;
		border-radius: 9px;
		background: var(--surface-subtle);
	}
	strong {
		min-width: 0;
		max-width: 65%;
		font-size: 12px;
		font-weight: 600;
		text-align: right;
		overflow-wrap: anywhere;
	}
</style>
