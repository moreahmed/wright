<script lang="ts">
	let { compact = false }: { compact?: boolean } = $props();
</script>

<span class="function-icon" class:compact aria-hidden="true">ƒ</span>

<style>
	.function-icon {
		display: grid;
		place-items: center;
		flex: 0 0 38px;
		width: 38px;
		height: 38px;
		border-radius: 11px;
		background: var(--surface-subtle);
		color: var(--content-strong);
		font:
			600 25px/1 Georgia,
			serif;
	}
	.compact {
		flex-basis: 22px;
		width: 22px;
		height: 22px;
		border-radius: 7px;
		font-size: 17px;
	}
</style>
