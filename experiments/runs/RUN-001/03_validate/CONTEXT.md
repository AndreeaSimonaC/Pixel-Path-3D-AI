# Validate the run

## Inputs
- Working (local) `../02_execute/output/changes.md`
- Reference (every run, repository root) `docs/07-experiments/evaluation.md` and `docs/00-context/isolation.md`

## Process
1. Read the local run brief and require any prior verdict to pass.
2. Compare evidence with task acceptance. Score 0–4 using the protocol. Separate tool failures, app failures, desktop, APK, installation and device results. Record resource usage, limitations, reproducibility and alternative ideas.

## Outputs
Create local `output/evaluation.md` and `output/check.md`.

## Check
Time, tool calls, resource usage and interventions are recorded or explicitly unavailable. Every score and claim is traceable. Missing measurements are unknown and unrun tests are explicit. Apply the experiment record verdict rules.
