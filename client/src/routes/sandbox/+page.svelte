<script lang="ts">
	import { resolve } from '$app/paths';
	import Whiteboard from '$lib/whiteboard/renderer/Whiteboard.svelte';
	import { ElementStore } from '$lib/whiteboard/renderer/ElementStore.svelte';
	import ElementComponentFactory from '$lib/whiteboard/renderer/ElementComponentFactory.svelte';
	import EntityCard from '$lib/sandbox/EntityCard.svelte';
	import { toEntityElements } from '$lib/sandbox/EntityElement';
	import { parseSource, type FileSkeleton } from '$lib/sandbox/parser';

	const sample = `class Account {
public:
    int balance;
    void deposit(int amount) {
        balance += amount;
    }
};

class Customer {
public:
    int id;
    Account account;
};`;
	let source = $state(sample);
	let language = $state('CPP');
	let parsing = $state(false);
	let waiting = $state(false);
	let error = $state('');
	let result = $state<FileSkeleton | null>(null);
	let revision = $state(0);
	let store = $state(new ElementStore({ getWhiteboardElements: async () => [] }));
	const factory = new ElementComponentFactory({ 'parser-entity': EntityCard });
	const entityCount = $derived(toEntityElements(result ?? { path: '', signatures: [] }).length);

	$effect(() => {
		const submittedSource = source;
		const submittedLanguage = language;
		const controller = new AbortController();
		error = '';
		parsing = false;
		waiting = Boolean(submittedSource.trim() && submittedLanguage.trim());
		if (!submittedSource.trim() || !submittedLanguage.trim()) {
			result = null;
			store = new ElementStore({ getWhiteboardElements: async () => [] });
			return;
		}
		const timer = setTimeout(() => {
			waiting = false;
			parsing = true;
			void parse(submittedSource, submittedLanguage, controller.signal);
		}, 400);
		return () => {
			clearTimeout(timer);
			controller.abort();
		};
	});

	async function parse(submittedSource: string, submittedLanguage: string, signal: AbortSignal) {
		try {
			const file = await parseSource(submittedSource, submittedLanguage, signal);
			if (signal.aborted) return;
			const elements = toEntityElements(file);
			store = new ElementStore({ getWhiteboardElements: async () => elements });
			result = file;
		} catch (cause) {
			if (signal.aborted) return;
			error = cause instanceof Error ? cause.message : 'Could not reach the parser.';
		} finally {
			if (!signal.aborted) parsing = false;
		}
	}

	function editorKeydown(event: KeyboardEvent) {
		if (event.key !== 'Tab' || event.shiftKey || event.ctrlKey || event.metaKey || event.altKey)
			return;
		event.preventDefault();
		const editor = event.currentTarget as HTMLTextAreaElement;
		const start = editor.selectionStart;
		const end = editor.selectionEnd;
		source = source.slice(0, start) + '    ' + source.slice(end);
		editor.value = source;
		editor.setSelectionRange(start + 4, start + 4);
	}
</script>

<svelte:head>
	<title>Parser sandbox · Wright</title>
	<meta
		name="description"
		content="Experiment with source parsers and inspect the resulting entity diagrams."
	/>
</svelte:head>

<main>
	<header class="page-header">
		<div class="ui-cluster">
			<a class="ui-button-ghost" href={resolve('/')}>← Board</a>
			<h1 class="ui-heading">Parser sandbox</h1>
		</div>
		<span class="ui-caption">Source code → entities</span>
	</header>
	<div class="workspace">
		<aside class="editor-panel" aria-label="Parser input">
			<div class="source-editor">
				<div class="panel-heading">
					<h2 class="ui-title">Source code</h2>
					<button
						class="ui-button-ghost"
						type="button"
						onclick={() => {
							source = sample;
							language = 'CPP';
						}}>Load example</button
					>
				</div>
				<label class="ui-overline" for="language">Parser language</label>
				<input
					class="ui-field"
					id="language"
					bind:value={language}
					list="parser-languages"
					required
					aria-describedby="language-hint"
				/>
				<datalist id="parser-languages"><option value="CPP">C++</option></datalist>
				<p class="ui-caption" id="language-hint">
					C++ (CPP) is currently registered. Enter another key to try a new backend
					parser.
				</p>
				<label class="ui-overline" for="source">Editor</label>
				<textarea
					id="source"
					bind:value={source}
					onkeydown={editorKeydown}
					spellcheck="false"
					autocapitalize="off"
					autocomplete="off"
					aria-describedby="editor-hint"
					wrap="off"
					required></textarea>
				<div class="editor-footer">
					<span id="editor-hint" class="ui-caption"
						>Updates automatically · Shift + Tab to leave</span
					><span class="ui-caption">{source.split('\n').length} lines</span>
				</div>
			</div>
			{#if error}<p class="error" role="alert">{error}</p>{/if}
			{#if result}<details>
					<summary>Parser response</summary>
					<pre>{JSON.stringify(result, null, 2)}</pre>
				</details>{/if}
		</aside>
		<section class="diagram-panel" aria-label="Entity diagram" aria-busy={parsing}>
			<div class="panel-heading">
				<div>
					<h2 class="ui-title">Entity diagram</h2>
					<p class="ui-caption" role="status">
						{parsing
							? 'Parsing source…'
							: waiting
								? 'Waiting for typing to pause…'
								: error
									? result
										? 'Showing the last successful result'
										: 'Unable to parse source'
									: result
										? `${entityCount} ${entityCount === 1 ? 'entity' : 'entities'} translated`
										: 'Enter source code and a parser language to start'}
					</p>
				</div>
				<button class="ui-button" onclick={() => (revision += 1)}>Reset view</button>
			</div>
			<div class="board">
				{#key revision}<Whiteboard {store} {factory} contained />{/key}
				{#if !result || entityCount === 0}
					<div class="empty-state">
						<span class="ui-badge-accent"
							>{result ? 'No entities' : 'Your parser playground'}</span
						>
						<h3 class="ui-title">
							{result
								? 'No entities were returned'
								: 'See the structure in your code'}
						</h3>
						<p class="ui-body">
							{result
								? 'Try a class or function declaration, then parse again.'
								: 'Write or paste source code to build a live entity diagram.'}
						</p>
					</div>
				{/if}
			</div>
			<footer class="board-footer ui-caption">Drag the board to pan · Scroll to zoom</footer>
		</section>
	</div>
</main>

<style>
	main {
		display: flex;
		flex-direction: column;
		height: 100dvh;
		min-height: 640px;
	}
	.page-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
		gap: 16px;
		padding: 16px 24px;
		border-bottom: 1px solid var(--border-default);
	}
	.workspace {
		display: grid;
		grid-template-columns: minmax(320px, 390px) minmax(0, 1fr);
		flex: 1;
		min-height: 0;
	}
	.editor-panel {
		padding: 20px;
		border-right: 1px solid var(--border-default);
		overflow: auto;
		background: var(--surface-raised);
	}
	.source-editor {
		display: flex;
		flex-direction: column;
		gap: 12px;
		min-height: 100%;
	}
	.panel-heading {
		display: flex;
		justify-content: space-between;
		align-items: center;
		gap: 12px;
	}
	textarea {
		flex: 1;
		width: 100%;
		min-height: 260px;
		resize: vertical;
		padding: 16px;
		border: 1px solid var(--border-default);
		border-radius: var(--radius-control);
		background: var(--surface-base);
		color: var(--content-strong);
		font:
			13px/1.7 ui-monospace,
			SFMono-Regular,
			Consolas,
			monospace;
		tab-size: 4;
	}
	.editor-footer {
		display: flex;
		justify-content: space-between;
		gap: 8px;
	}
	.diagram-panel {
		display: flex;
		flex-direction: column;
		min-height: 0;
	}
	.diagram-panel > .panel-heading {
		padding: 16px 24px;
		border-bottom: 1px solid var(--border-default);
		background: var(--surface-raised);
	}
	.board {
		position: relative;
		flex: 1;
		min-height: 340px;
	}
	.board-footer {
		padding: 10px 24px;
		border-top: 1px solid var(--border-default);
	}
	.empty-state {
		position: absolute;
		top: 50%;
		left: 50%;
		transform: translate(-50%, -50%);
		width: min(320px, 80%);
		text-align: center;
		pointer-events: none;
	}
	.empty-state h3 {
		margin: 16px 0 8px;
	}
	.error {
		margin-top: 16px;
		padding: 12px;
		border: 1px solid #e8a8a8;
		border-radius: var(--radius-control);
		background: #fff2f2;
		color: #9b2424;
		overflow-wrap: anywhere;
	}
	details {
		margin-top: 16px;
	}
	summary {
		cursor: pointer;
		font-weight: 500;
	}
	pre {
		max-height: 320px;
		overflow: auto;
		margin-top: 12px;
		padding: 12px;
		background: var(--surface-subtle);
		font-size: 12px;
	}
	@media (max-width: 760px) {
		main {
			height: auto;
			min-height: 100dvh;
		}
		.page-header {
			padding: 12px;
		}
		.page-header > .ui-caption {
			display: none;
		}
		.workspace {
			grid-template-columns: minmax(0, 1fr);
		}
		.editor-panel {
			border-right: 0;
			border-bottom: 1px solid var(--border-default);
		}
		.diagram-panel {
			min-height: 560px;
		}
	}
</style>
