# sv

Everything you need to build a Svelte project, powered by [`sv`](https://github.com/sveltejs/cli).

## Creating a project

If you're seeing this, you've probably already done this step. Congrats!

```sh
# create a new project
npx sv create my-app
```

To recreate this project with the same configuration:

```sh
# recreate this project
npx sv@0.17.0 create --template minimal --types ts --add prettier vitest="usages:unit,component" playwright tailwindcss="plugins:none" sveltekit-adapter="adapter:auto" storybook eslint --install npm ./
```

## Developing

Copy `.env.example` to `.env` and set `VITE_API_URL` to the backend origin (no `/api`
suffix). Open `/sandbox` or use the Parser sandbox link on the board. The sandbox
automatically posts raw source text to `POST /anatomy/file/parse?language=CPP` after
400 ms without edits, displays the returned
entity signatures, and exposes the JSON response for inspection. Start with the
included C++ example; CPP is currently the backend's registered translator.

If `VITE_API_URL` is omitted, requests use the client origin, which requires routing
`/anatomy` to the backend. Use an API origin reachable by the browser, with a trusted
certificate when using HTTPS.

Once you've created a project and installed dependencies with `npm install` (or `pnpm install` or `yarn`), start a development server:

```sh
npm run dev

# or start the server and open the app in a new browser tab
npm run dev -- --open
```

## Building

To create a production version of your app:

```sh
npm run build
```

You can preview the production build with `npm run preview`.

> To deploy your app, you may need to install an [adapter](https://svelte.dev/docs/kit/adapters) for your target environment.
