<script lang="ts">
	import { resolve } from '$app/paths';
	import { ElementStore } from '$lib/whiteboard/renderer/ElementStore.svelte';
	import Whiteboard from '$lib/whiteboard/renderer/Whiteboard.svelte';

	const store = new ElementStore({
		getWhiteboardElements: async () => []
	});
</script>

<Whiteboard {store} />

<a
	class="ui-button"
	href={resolve('/sandbox')}
	style="position: fixed; top: 16px; right: 16px; z-index: 10;">Parser sandbox</a
>
