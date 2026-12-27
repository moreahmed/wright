<script lang="ts">
  const apiBaseUrl = import.meta.env.VITE_API_URL;

  let connecting = $state(false);
  let error = $state("");

  async function connectGitHub() {
    connecting = true;
    error = '';

    try {
      const response = await fetch(
        `${apiBaseUrl}/api/integrations/github/install`,
        {
          method: 'POST',
          credentials: 'include',
          headers: {
            'Content-Type': 'application/json'
          }
        }
      );

      if (!response.ok) {
        throw new Error('Could not start GitHub connection.');
      }

      const result = await response.json();

      // The backend creates the URL and state.
      window.location.assign(result.installUrl);
    } catch (e) {
      error = e instanceof Error
        ? e.message
        : 'Something went wrong.';
      connecting = false;
    }
  }
</script>

<button onclick={connectGitHub} disabled={connecting}>
  {connecting ? 'Redirecting...' : 'Connect GitHub'}
</button>

{#if error}
  <p role="alert">{error}</p>
{/if}