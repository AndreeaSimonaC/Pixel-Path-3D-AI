---
type: experiment
status: briefed
---
# {Run ID and task}

## Inputs
- Working brief below. Replace every placeholder before starting.
- Reference (every run) `experiments/CONTEXT.md` and `docs/07-experiments/setup.md` from repository root.

## Brief
- {Objective, task IDs, structured or autonomous, routing condition, independent or cumulative, replicate}
- {Exact prompt, baseline commit, versions, machine, agent, model tag, quantization, tools, permitted data and targets}
- {Independent branch and workspace, context settings, initial uncapped time and interactions or later controlled limits, allowed operations, start time, evidence requirements}

## Process
1. Mark active and follow [plan](01_plan/CONTEXT.md), [execute](02_execute/CONTEXT.md), [validate](03_validate/CONTEXT.md) in order.
2. Apply the record verdict rules at each boundary. In autonomous mode the agent checks its own plan and slices without soliciting routine direction.
3. Set status to blocked, failed or complete and record end time.

## Outputs
Local stage outputs and verdicts. Link evidence from the evaluation.

## Check
Compare the brief against all stage records. Mark complete only if the record contract passes. A complete evaluation can document a broken application.
