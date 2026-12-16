---
type: protocol
layer: reference
---
# Experiment setup
Use the independent experimental repository and Unity project; never use original thesis directory. Commit documentation and common Unity/XR baseline before model-specific work. Use separate clones/worktrees and Blender files for each agent. Confirm active MCP editor target every time. Install local runtime/agent and model outside Unity; connect Unity MCP and Blender MCP according to their actual current documentation. Record exact installed revisions before each run. See [skill confirmation](../00-context/verification.md).

Owner-reported Acer Nitro 5 with Intel Core i5-9300H, 32 GB RAM and NVIDIA GTX 1650 with 4 GB VRAM. Installed local models through Ollama and OpenCode include Qwen 3.5 4B, Qwen 3.5 9B, Qwen 2.5 Coder 14B, GPT-OSS 20B and Qwen 3.5 27B. Cloud comparison uses OpenAI Codex through ChatGPT Plus. Owner reports both OpenCode and Codex connected to Unity MCP (port 8081) and Blender MCP. Verify targets and actual availability before use. Installed models have no implied performance or context guarantees.

 Keep one local model loaded when possible; measure RAM/VRAM with Unity and Blender running. Cloud processing is not fully local; use only authorized project data. No paid API without explicit approval.

## Initial exploratory runs

Use the same starting commit, prompt within each condition and allowed tools for comparable runs. Impose no fixed time or interaction cap. Measure effort using the [evaluation protocol](evaluation.md), including incomplete runs. Record actual platform limits or interruptions separately. Fixed budgets may be introduced prospectively for later controlled comparisons. Track model/agent/package versions, quantization, context limits, machine and settings. Keep each implementation and its logs on its own branch and workspace. Share only the approved common baseline. Do not read, merge, copy or relay another branch's generated code, assets, solutions, assumptions or corrective hints. Keep comparative analysis outside agent inputs.

## Experimental conditions

Study independent reconstruction feasibility, local versus cloud capabilities and limitations, ICM effects and alternative solutions worth evaluating for the original application. Compare ideas through documented evidence only. Keep the original project isolated.

- Structured ICM uses selected T01–T14 module tasks, with T16 optional. Follow task routes, validate each slice and record handoffs. A cumulative build may reuse its own earlier work. Independent trials start clean.
- Autonomous T15 receives the broad prompt once. The agent may freely consult all shared ICM documentation and chooses its own reading order and implementation sequence. Run-specific records remain private to each branch. Do not feed module prompts or corrective coaching. Capture checkpoints without extra human gates except required approvals. Record all interventions and internal retrieval, including any use of ICM.
- Changing prompt breadth and autonomy together confounds attribution. A separate non-ICM baseline is optional. If later testing the effect of ICM, pair equivalent tasks with the same model, prompt, evidence and budget, varying only structured routing versus direct access to the same specifications. Keep safety rules in both conditions. Mark uncontrolled comparisons descriptive.
- Configure context per run. Record requested and effective windows, response reserve, retrieval order, text and image inputs, observed usage, truncation and fallback. Use unknown for unavailable metrics. Test multiple feasible budgets and report failures. Split reads before overflow and record any deviation. The skill's approximate 8k step guideline is a planning aid only. Never infer capacity from parameter count.
