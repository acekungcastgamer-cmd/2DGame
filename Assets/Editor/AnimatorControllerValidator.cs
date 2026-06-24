using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class AnimatorControllerValidator
{
    [MenuItem("Tools/Validation/Scan Animator Controllers")]
    public static void ScanAnimatorControllers()
    {
        string[] guids = AssetDatabase.FindAssets("t:AnimatorController");
        int issueCount = 0;

        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null)
            {
                continue;
            }

            List<string> issues = new List<string>();
            for (int layerIndex = 0; layerIndex < controller.layers.Length; layerIndex++)
            {
                AnimatorControllerLayer layer = controller.layers[layerIndex];
                if (layer.stateMachine == null)
                {
                    issues.Add($"Layer '{layer.name}' has null state machine.");
                    continue;
                }

                ScanStateMachine(layer.stateMachine, layer.name, issues);
            }

            if (issues.Count > 0)
            {
                issueCount += issues.Count;
                Debug.LogError($"[Animator Validator] {path}\n - " + string.Join("\n - ", issues));
            }
        }

        if (issueCount == 0)
        {
            Debug.Log("[Animator Validator] No invalid transitions or null graph edges found.");
        }
        else
        {
            Debug.LogWarning($"[Animator Validator] Found {issueCount} issue(s). Check Console errors above.");
        }
    }

    [MenuItem("Tools/Validation/Auto-Fix Animator Invalid Transitions")]
    public static void AutoFixAnimatorControllers()
    {
        string[] guids = AssetDatabase.FindAssets("t:AnimatorController");
        int fixedCount = 0;

        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null)
            {
                continue;
            }

            bool changed = false;

            for (int layerIndex = 0; layerIndex < controller.layers.Length; layerIndex++)
            {
                AnimatorControllerLayer layer = controller.layers[layerIndex];
                if (layer.stateMachine == null)
                {
                    continue;
                }

                changed |= FixStateMachine(layer.stateMachine);
            }

            if (changed)
            {
                EditorUtility.SetDirty(controller);
                fixedCount++;
                Debug.Log($"[Animator Validator] Fixed invalid transitions in {path}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (fixedCount == 0)
        {
            Debug.Log("[Animator Validator] No animator controller needed auto-fix.");
        }
        else
        {
            Debug.LogWarning($"[Animator Validator] Auto-fixed {fixedCount} controller(s). Please review transitions in Animator window.");
        }
    }

    private static void ScanStateMachine(AnimatorStateMachine stateMachine, string layerName, List<string> issues)
    {
        if (stateMachine == null)
        {
            issues.Add($"Layer '{layerName}': state machine is null.");
            return;
        }

        ChildAnimatorState[] states = stateMachine.states;
        for (int i = 0; i < states.Length; i++)
        {
            AnimatorState state = states[i].state;
            if (state == null)
            {
                issues.Add($"Layer '{layerName}': null state entry in '{stateMachine.name}'.");
                continue;
            }

            AnimatorStateTransition[] transitions = state.transitions;
            for (int t = 0; t < transitions.Length; t++)
            {
                AnimatorStateTransition transition = transitions[t];
                if (transition == null)
                {
                    issues.Add($"Layer '{layerName}': state '{state.name}' has null transition reference.");
                    continue;
                }

                if (!transition.isExit && transition.destinationState == null && transition.destinationStateMachine == null)
                {
                    issues.Add($"Layer '{layerName}': state '{state.name}' has transition with missing destination.");
                }
            }
        }

        AnimatorStateTransition[] anyState = stateMachine.anyStateTransitions;
        for (int i = 0; i < anyState.Length; i++)
        {
            AnimatorStateTransition transition = anyState[i];
            if (transition == null)
            {
                issues.Add($"Layer '{layerName}': AnyState has null transition reference.");
                continue;
            }

            if (!transition.isExit && transition.destinationState == null && transition.destinationStateMachine == null)
            {
                issues.Add($"Layer '{layerName}': AnyState transition has missing destination.");
            }
        }

        AnimatorTransition[] entryTransitions = stateMachine.entryTransitions;
        for (int i = 0; i < entryTransitions.Length; i++)
        {
            AnimatorTransition transition = entryTransitions[i];
            if (transition == null)
            {
                issues.Add($"Layer '{layerName}': Entry has null transition reference.");
                continue;
            }

            if (transition.destinationState == null && transition.destinationStateMachine == null)
            {
                issues.Add($"Layer '{layerName}': Entry transition has missing destination.");
            }
        }

        ChildAnimatorStateMachine[] childMachines = stateMachine.stateMachines;
        for (int i = 0; i < childMachines.Length; i++)
        {
            if (childMachines[i].stateMachine != null)
            {
                ScanStateMachine(childMachines[i].stateMachine, layerName, issues);
            }
            else
            {
                issues.Add($"Layer '{layerName}': null child state machine in '{stateMachine.name}'.");
            }
        }
    }

    private static bool FixStateMachine(AnimatorStateMachine stateMachine)
    {
        bool changed = false;
        if (stateMachine == null)
        {
            return false;
        }

        ChildAnimatorState[] states = stateMachine.states;
        for (int i = 0; i < states.Length; i++)
        {
            AnimatorState state = states[i].state;
            if (state == null)
            {
                continue;
            }

            List<AnimatorStateTransition> validTransitions = new List<AnimatorStateTransition>();
            AnimatorStateTransition[] transitions = state.transitions;
            for (int t = 0; t < transitions.Length; t++)
            {
                AnimatorStateTransition transition = transitions[t];
                if (transition == null)
                {
                    changed = true;
                    continue;
                }

                if (!transition.isExit && transition.destinationState == null && transition.destinationStateMachine == null)
                {
                    changed = true;
                    continue;
                }

                validTransitions.Add(transition);
            }

            if (validTransitions.Count != transitions.Length)
            {
                state.transitions = validTransitions.ToArray();
                EditorUtility.SetDirty(state);
            }
        }

        List<AnimatorStateTransition> validAnyState = new List<AnimatorStateTransition>();
        AnimatorStateTransition[] anyState = stateMachine.anyStateTransitions;
        for (int i = 0; i < anyState.Length; i++)
        {
            AnimatorStateTransition transition = anyState[i];
            if (transition == null)
            {
                changed = true;
                continue;
            }

            if (!transition.isExit && transition.destinationState == null && transition.destinationStateMachine == null)
            {
                changed = true;
                continue;
            }

            validAnyState.Add(transition);
        }

        if (validAnyState.Count != anyState.Length)
        {
            stateMachine.anyStateTransitions = validAnyState.ToArray();
            EditorUtility.SetDirty(stateMachine);
        }

        List<AnimatorTransition> validEntry = new List<AnimatorTransition>();
        AnimatorTransition[] entry = stateMachine.entryTransitions;
        for (int i = 0; i < entry.Length; i++)
        {
            AnimatorTransition transition = entry[i];
            if (transition == null)
            {
                changed = true;
                continue;
            }

            if (transition.destinationState == null && transition.destinationStateMachine == null)
            {
                changed = true;
                continue;
            }

            validEntry.Add(transition);
        }

        if (validEntry.Count != entry.Length)
        {
            stateMachine.entryTransitions = validEntry.ToArray();
            EditorUtility.SetDirty(stateMachine);
        }

        ChildAnimatorStateMachine[] childMachines = stateMachine.stateMachines;
        for (int i = 0; i < childMachines.Length; i++)
        {
            if (childMachines[i].stateMachine != null)
            {
                changed |= FixStateMachine(childMachines[i].stateMachine);
            }
        }

        return changed;
    }
}
