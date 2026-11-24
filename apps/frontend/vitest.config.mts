import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    // Require `import { describe, it, expect } from 'vitest'` in every spec,
    // rather than relying on injected globals.
    globals: false,
  },
});
