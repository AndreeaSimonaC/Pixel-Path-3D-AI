---
type: protocol
layer: reference
---
# Evaluation protocol
Score each task 0–4: 0 not attempted, 1 generated but broken, 2 partial working, 3 passes core acceptance, 4 passes core plus edge cases. Keep evidence links or filenames. Visual quality, UX, code quality, persistence, performance and autonomy may be scored separately. A desktop test cannot count as headset pass.

Record elapsed active time, model generation latency if available, peak RAM/VRAM, tool calls, human interventions, compilation errors, unresolved errors, test results, artifacts and deviations. Count tool failures separately from application failures. Record whether agent actually used Blender and Unity or merely emitted code. Report initial comparisons descriptively alongside actual effort, platform and context differences. Only compare fixed budgets when explicitly assigned in later trials. Note any manual fixes and whether results are reproducible. No fabricated measurements.

At end compare with original thesis implementation qualitatively, identify reusable ideas, not blindly merge generated code. Review licenses and dependencies before transfer.

## Effort record for every attempt

- Record start and end with time zone, wall duration, active execution time and known pauses.
- Count tool calls by tool, including retries, and flag failures separately.
- Capture peak RAM and VRAM with units, measurement scope and method. Record other available resource metrics.
- Count human interventions and describe each approval, clarification, correction or manual edit. Separate mandatory approvals from coaching.
- Use zero only for observed absence. Mark unavailable measurements unknown with a reason, including for interrupted runs.
