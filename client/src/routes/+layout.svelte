<script lang="ts">
	import './layout.css';

	let { children } = $props();
</script>

<svelte:head><link rel="icon" href="logo/favicon.ico" /></svelte:head>
{@render children()}
