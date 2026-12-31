<script lang="ts">
	import type { FunctionElement } from './FunctionElement';
	import FunctionIcon from './FunctionIcon.svelte';
	let { element }: { element: FunctionElement } = $props();
</script>

<span class="function-signature" data-element-id={element.id} title={element.displayName}>
	<FunctionIcon compact />
	<span class="name"
		>{element.signature.name.includes('(')
			? element.signature.name
			: `${element.signature.name}(${element.parameters.length ? '…' : ''})`}</span
	>
	{#if element.parameters.length}<span
			class="parameter-count"
			aria-label={`${element.parameters.length} parameters`}
			>{element.parameters.length}p</span
		>{/if}
	{#if element.signature.datatype}<span
			class="datatype"
			title={`Returns ${element.signature.datatype}`}>{element.signature.datatype}</span
		>{/if}
</span>

<style>
	.function-signature {
		display: flex;
		align-items: center;
		gap: 7px;
		min-width: 0;
		flex: 1;
		overflow: hidden;
		font-size: 13px;
		line-height: 32px;
	}
	.name {
		overflow: hidden;
		text-overflow: ellipsis;
		white-space: nowrap;
		flex: 1;
		font-weight: 500;
	}
	.datatype {
		color: var(--content-strong);
		background: var(--surface-subtle);
		border-radius: 5px;
		padding: 2px 6px;
		font-size: 11px;
		font-weight: 600;
		line-height: 18px;
		overflow: hidden;
		text-overflow: ellipsis;
		white-space: nowrap;
		max-width: 30%;
	}
	.parameter-count {
		flex-shrink: 0;
		color: var(--content-muted);
		font-size: 10px;
	}
</style>
