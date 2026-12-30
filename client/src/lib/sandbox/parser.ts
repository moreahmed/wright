import type { FileSkeleton } from '$lib/anatomy/types';
export type { FileSkeleton, Signature } from '$lib/anatomy/types';

export async function parseSource(
	source: string,
	language: string,
	signal?: AbortSignal
): Promise<FileSkeleton> {
	const base = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '');
	const response = await fetch(
		`${base}/anatomy/file/parse?language=${encodeURIComponent(language)}`,
		{
			method: 'POST',
			headers: { 'Content-Type': 'text/plain; charset=utf-8' },
			body: source,
			...(signal ? { signal } : {})
		}
	);
	if (!response.ok) {
		const body = await response.json().catch(() => null);
		throw new Error(
			body?.error ?? body?.detail ?? body?.title ?? `Parsing failed (${response.status}).`
		);
	}
	return response.json();
}
