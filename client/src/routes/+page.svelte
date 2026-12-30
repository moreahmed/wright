<script lang="ts">
	import { resolve } from '$app/paths';
	import { ElementStore } from '$lib/renderer/ElementStore.svelte';
	import Whiteboard from '$lib/renderer/Renderer.svelte';

	const store = new ElementStore({
		getElements: async () => []
	});
</script>

<Whiteboard {store} />

<a
	class="ui-button"
	href={resolve('/sandbox')}
	style="position: fixed; top: 16px; right: 16px; z-index: 10;">Parser sandbox</a
>
