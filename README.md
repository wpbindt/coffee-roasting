# CoffeeRoasting

<a alt="Nx logo" href="https://nx.dev" target="_blank" rel="noreferrer"><img src="https://raw.githubusercontent.com/nrwl/nx/master/images/nx-logo.png" width="45"></a>

✨ Your new, shiny [Nx workspace](https://nx.dev) is ready ✨.

[Learn more about this workspace setup and its capabilities](https://nx.dev/getting-started/intro#learn-nx?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects) or run `npx nx graph` to visually explore what was created. Now, let's get you up to speed!

## Running the acceptance tests

The acceptance tests drive a real browser against a running application. They do
**not** start anything themselves — that is the developer's job. Start what you
need in separate terminals first, then run the tests.

```sh
# terminal 1
npx nx serve backend

# terminal 2
npx nx serve frontend

# terminal 3
npx nx ui acceptance-tests
```

The homepage fetches its content from the backend, so a `ui` run needs **both**
servers. The frontend calls `http://localhost:5080/guide` directly — the URL is
hardcoded in `apps/frontend/src/app/app.ts`, and the backend allows the
`http://localhost:4200` origin via CORS (`apps/backend/Program.cs`). Both are
hardcoded for local development and will need to come from configuration before
this runs anywhere else.

```sh
# terminal 1
npx nx serve backend

# terminal 2
npx nx no-ui acceptance-tests
```

If you forget, the failure is explicit — `net::ERR_CONNECTION_REFUSED at
http://localhost:4200/` for the frontend, `Connection refused (localhost:5080)`
for the backend. A stopped server never looks like a missing feature.

| App | Default address | Override with |
| --- | --- | --- |
| frontend | `http://localhost:4200` | `FRONTEND_URL` |
| backend | `http://localhost:5080` | `BACKEND_URL` |

### Choosing a target

`ACCEPTANCE_TEST_TARGET` selects how the scenarios reach the application. It is
required, and matched exactly — leaving it unset, or giving it anything other
than the values below, fails the run with a message listing what is supported.

| Value | Meaning |
| --- | --- |
| `ui` | Drive a real browser against the frontend. |
| `backend` | Drive the backend's HTTP API over a real socket, no browser. |
| `no-io` | Call the backend's request handlers in-process, against in-memory repositories. No socket, no database, nothing to start. |

There is one Nx target per value, each setting the variable itself, so no shell
ceremony is needed:

| Target | Runs with | Needs running |
| --- | --- | --- |
| `npx nx ui acceptance-tests` | `ui` | frontend **and** backend |
| `npx nx no-ui acceptance-tests` | `backend` | backend |
| `npx nx no-io acceptance-tests` | `no-io` | **nothing** |

Each sets the variable through `options.env`, which wins over anything exported
in your shell — so `ACCEPTANCE_TEST_TARGET=backend npx nx ui ...` will still
run the UI target. Use the matching Nx target, or invoke `dotnet test` directly.
`BACKEND_URL` and `FRONTEND_URL` are not set by any target, so those still work
from the shell (and `BACKEND_URL` is simply unused by `no-io`).

`no-io` does not host the backend over HTTP at all. `BackendHooks` builds the
composition root into a plain `ServiceCollection` and drives it through
`InProcessServiceCommunicator`, which hands each request straight to the
`RequestDispatcher`. The Nx target also sets `EXECUTION_ENVIRONMENT=in_memory`,
so the repositories are the in-memory ones rather than EF Core against SQL
Server.

It is the fastest target and the only one that needs no terminal of its own,
but it verifies **less** than `no-ui` does. Two layers are missing:

- **The HTTP pipeline** — routing, model binding, JSON serialisation, status
  codes, the tenant header, the exception handler that turns a rejected request
  into a 400. `HttpServiceCommunicator` goes through all of it; the in-process
  communicator goes through none of it.
- **SQL Server** — anything the real database does differently from a
  dictionary. Row ordering is the live example: `GetBeans` has no `ORDER BY`, so
  SQL Server may return beans in any order, while the in-memory repository
  always preserves insertion order. `Save two types of beans` asserts on order,
  and so fails intermittently under `no-ui` and never under `no-io`.

So run `no-io` while you work and `no-ui` before you push. On a suite grown to
1600 scenarios, `no-io` costs about 0.33 ms per scenario against `no-ui`'s
1.32 ms — roughly half of that gap is the HTTP round trip and half is SQL
Server.

The feature files are the same either way; only the driver behind the steps
changes. Be aware that the two drivers currently verify slightly different
things: the UI driver checks for a button whose accessible name is "Guide to
coffee roasting", while the backend driver can only check that `/guide` returns
a URL, because the payload carries no name.

## Run tasks

To run tasks with Nx use:

```sh
npx nx <target> <project-name>
```

For example:

```sh
npx nx build myproject
```

These targets are either [inferred automatically](https://nx.dev/concepts/inferred-tasks?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects) or defined in the `project.json` or `package.json` files.

[More about running tasks in the docs &raquo;](https://nx.dev/features/run-tasks?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)

## Add new projects

While you could add new projects to your workspace manually, you might want to leverage [Nx plugins](https://nx.dev/concepts/nx-plugins?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects) and their [code generation](https://nx.dev/features/generate-code?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects) feature.

To install a new plugin you can use the `nx add` command. Here's an example of adding the React plugin:

```sh
npx nx add @nx/react
```

Use the plugin's generator to create new projects. For example, to create a new React app or library:

```sh
# Generate an app
npx nx g @nx/react:app demo

# Generate a library
npx nx g @nx/react:lib some-lib
```

You can use `npx nx list` to get a list of installed plugins. Then, run `npx nx list <plugin-name>` to learn about more specific capabilities of a particular plugin. Alternatively, [install Nx Console](https://nx.dev/getting-started/editor-setup?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects) to browse plugins and generators in your IDE.

[Learn more about Nx plugins &raquo;](https://nx.dev/concepts/nx-plugins?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects) | [Browse the plugin registry &raquo;](https://nx.dev/plugin-registry?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)

## Set up CI!

### Step 1

To connect to Nx Cloud, run the following command:

```sh
npx nx connect
```

Connecting to Nx Cloud ensures a [fast and scalable CI](https://nx.dev/ci/intro/why-nx-cloud?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects) pipeline. It includes features such as:

- [Remote caching](https://nx.dev/ci/features/remote-cache?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)
- [Task distribution across multiple machines](https://nx.dev/ci/features/distribute-task-execution?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)
- [Automated e2e test splitting](https://nx.dev/ci/features/split-e2e-tasks?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)
- [Task flakiness detection and rerunning](https://nx.dev/ci/features/flaky-tasks?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)

### Step 2

Use the following command to configure a CI workflow for your workspace:

```sh
npx nx g ci-workflow
```

[Learn more about Nx on CI](https://nx.dev/ci/intro/ci-with-nx#ready-get-started-with-your-provider?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)

## Install Nx Console

Nx Console is an editor extension that enriches your developer experience. It lets you run tasks, generate code, and improves code autocompletion in your IDE. It is available for VSCode and IntelliJ.

[Install Nx Console &raquo;](https://nx.dev/getting-started/editor-setup?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)

## Useful links

Learn more:

- [Learn more about this workspace setup](https://nx.dev/getting-started/intro#learn-nx?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)
- [Learn about Nx on CI](https://nx.dev/ci/intro/ci-with-nx?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)
- [Releasing Packages with Nx release](https://nx.dev/features/manage-releases?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)
- [What are Nx plugins?](https://nx.dev/concepts/nx-plugins?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)

And join the Nx community:

- [Discord](https://go.nx.dev/community)
- [Follow us on X](https://twitter.com/nxdevtools) or [LinkedIn](https://www.linkedin.com/company/nrwl)
- [Our Youtube channel](https://www.youtube.com/@nxdevtools)
- [Our blog](https://nx.dev/blog?utm_source=nx_project&utm_medium=readme&utm_campaign=nx_projects)
