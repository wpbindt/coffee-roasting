# CoffeeRoasting

```sh
pnpm install
```

## Running the app

One terminal each — these keep running.

```sh
npx nx db backend        # SQL Server in Docker
npx nx serve backend     # http://localhost:5080
npx nx serve frontend    # http://localhost:4200
```

## Unit tests

```sh
npx nx run-many -t test --exclude acceptance-tests
```

## Acceptance tests

| Command | Needs running |
| --- | --- |
| `npx nx no-io acceptance-tests` | fake ports, both driving and driven |
| `npx nx no-ui acceptance-tests` | backend |
| `npx nx ui acceptance-tests` | backend **and** frontend |

## Database migrations

```sh
npx nx add-migration backend --args="--name=AddThing"
```

Applied when the backend starts.
