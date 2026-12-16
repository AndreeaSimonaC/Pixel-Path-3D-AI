# Experiment records

## Inputs
- Working input is the authorized trial brief.
- Reference (every run) `../docs/07-experiments/setup.md`, `../docs/07-experiments/evaluation.md`, `../_templates/experiment-run/CONTEXT.md`.

## Process
1. For a new authorized trial copy the entire experiment-run template to a fresh `experiments/runs/RUN-NNN/` and fill its brief. Create runs only when needed. Relative paths in run contracts are relative to the repository root unless identified as local.
2. Follow the three local contracts in order. Each automated check writes `check.md` beside its output starting with `pass` or `fail: <reason>`. Blank templates and missing verdicts never count as a pass. Stop on failure, preserve failed attempts and rerun after an authorized correction. A human check records reviewer and verdict.
3. Link the run in [results](results.md) and append decisions to [history](decisions.md). Generate the run list from the root with `python -I _tools/index.py experiments/runs` after status changes.

## Outputs
One independent run folder, dated log entries and generated run list.

## Check
Accept a completed record only when all three verdicts pass, artifacts resolve and every claimed result has evidence. Retain blocked and failed records with their actual status.
