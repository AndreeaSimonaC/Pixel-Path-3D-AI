# Maintain the shared specification

## Inputs
- Working input is the requested correction or supplied evidence.
- Reference [map](00-context/index.md), [evidence rules](00-context/evidence-policy.md) and selected module contract.

## Process
1. Locate the authoritative topic and inspect dependent claims.
2. Preserve reported history. Link related topics and update verification status with evidence.
3. Run `python -I _tools/links.py` from the repository root.

## Outputs
Updated topic and [decision log](../experiments/decisions.md). Write the validation verdict to `check.md` here.

## Check
Pass only if links resolve, sources remain distinguishable and no requirement or unresolved item disappeared.
