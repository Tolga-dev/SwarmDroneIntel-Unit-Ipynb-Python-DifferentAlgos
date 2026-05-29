using System;
using System.Collections.Generic;
using UnityEngine;

namespace HiddenMarkovModels
{
    public class Vibertor : MonoBehaviour
    {
        static readonly string[] States = { "Rainy", "Sunny" };
        static readonly string[] Observations = { "Walk", "Shop", "Clean" };
        static readonly Dictionary<string, double> StartProbability = new Dictionary<string, double>
        {
            { "Rainy", 0.6 },
            { "Sunny", 0.4 }
        };
        static readonly Dictionary<string, Dictionary<string, double>> TransitionProbability = new Dictionary<string, Dictionary<string, double>>
        {
            { "Rainy", new Dictionary<string, double> { { "Rainy", 0.7 }, { "Sunny", 0.3 } } },
            { "Sunny", new Dictionary<string, double> { { "Rainy", 0.4 }, { "Sunny", 0.6 } } }
        };
        static readonly Dictionary<string, Dictionary<string, double>> EmissionProbability = new Dictionary<string, Dictionary<string, double>>
        {
            { "Rainy", new Dictionary<string, double> { { "Walk", 0.1 }, { "Shop", 0.4 }, { "Clean", 0.5 } } },
            { "Sunny", new Dictionary<string, double> { { "Walk", 0.6 }, { "Shop", 0.3 }, { "Clean", 0.1 } } }
        };

        public void Start()
        {
            var obsSequence = new[] { "Walk", "Shop", "Clean" };
            var result = VibertiCalculator.Viterbi(obsSequence, States, StartProbability, TransitionProbability, EmissionProbability);
            Debug.Log($"Most probable state sequence: {string.Join(" -> ", result.Item2)}");
            Debug.Log($"Probability of the sequence: {result.Item1}");
        }
    }
}