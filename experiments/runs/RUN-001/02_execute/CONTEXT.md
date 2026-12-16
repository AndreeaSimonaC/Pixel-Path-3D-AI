# Execute the run

## Inputs
- Working (local) `../01_plan/output/plan.md`
- Reference (every run, repository root) `docs/07-experiments/setup.md` and `docs/00-context/isolation.md`

## Process
1. Read the local run brief and require any prior verdict to pass.
2. Confirm the plan passed. For authorized implementation only, follow isolation and compile, inspect console and test each slice. Log independent assumptions in the branch decision log and retain VERIFY. Record changes, tools, loaded context, timings, errors, interventions, deviations and evidence paths.

## Outputs
Create local `output/changes.md` and `output/check.md`.

## Check
Every attempted slice has observed checks or a documented blocker. Stop on failed checks and preserve partial evidence. Apply the experiment record verdict rules.
