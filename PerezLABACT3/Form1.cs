using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PerezLABACT3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private bool IsNumeric(string value)
        {
            return double.TryParse(value, out _);
        }

        private string Affordability(double budget, double cost)
        {
            string status = "Affordable";
            if (budget > cost) { return status; }

            else if (budget == cost)
            {
                return "Critical";
            }

            else
            {
                return "Not affordable";

            }
        }
        private string ComputePriority(int importance, string urgency)
        {
            double urgScore = urgency == "Low" ? 2 : (urgency == "Medium" ? 3 : 5);
            double score = (importance * 0.50) + urgScore;

            if (score <= 4) return $"Low Priority (Score: {score})";
            if (score <= 7) return $"Medium Priority (Score: {score})";
            return $"High Priority (Score: {score})";
        }

        private string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low") return "Safe";
            if (riskLevel == "Medium") return "Moderate";
            return "High Risky";
        }

        private string GenerateDecision(string affordability, string priorityResult, string riskResult)
        {
            bool isAffordable = affordability == "Affordable";
            bool isCritical = affordability == "Critical";
            bool isHighPrio = priorityResult.Contains("High Priority");
            bool isMediumPrio = priorityResult.Contains("Medium Priority");
            bool isSafe = riskResult == "Safe";
            bool isModerate = riskResult == "Moderate";
            bool isHighRisk = riskResult == "High Risk";
            if (!isAffordable && !isCritical && isHighRisk) return "Not Recommended";
            if (isAffordable && isHighPrio && (isSafe || isModerate)) return "Proceed Immediately";
            if ((isAffordable || isCritical) && (isModerate || isHighRisk || isMediumPrio)) return "Proceed with Caution";
            if (isCritical || isHighRisk) return "Delay Decision";

            return "Proceed with Caution";
        }

        private string GenerateExplanation(string affordability, string riskResult, string decision)
        {        // | basta or &&and//
            string nig1 = affordability == "Affordable" ? "You can buy this as you have higher budget."
                          : affordability == "Critical" ? "lil brio if you do this you will be hella broke" : "If you do this your happy then | ";

            string nig2 = riskResult == "Safe" ? "Risk levels are within acceptable limits good."
                           : riskResult == "Moderate" ? "There is some risk involved not bad still" : "SO Risky come on ";

            string nig3 = decision == "Proceed Immediately" ? "HURRY UP OUT OF TIME "
                        : decision == "Proceed with Caution" ? "Slight Risk not bad"
                        : decision == "Delay Decision" ? "No comment" : "Dont Do it";

            return $"{nig1} {nig2} {nig3}";
        }

        private void DisplayResult(string affordability, string priorityResult, string riskResult, string decision, string explanation)
        {
            txtOutput.Text =
                $"Affordability : {affordability}\r\n" +
                $"Priority      : {priorityResult}\r\n" +
                $"Risk Level    : {riskResult}\r\n" +
                $"Final Decision: {decision}\r\n" +
                $"\r\nExplanation: {explanation}";
        }
        private void lstImportance_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (Importance.SelectedItem == null || Urgency.SelectedItem == null || RiskLevel.SelectedItem == null)
            {
                MessageBox.Show("Please select an option from all lists.", "Selection Missing");
                return;
            }
            string budgetInput = txtBudget.Text;
            string costInput = txtEstCost.Text;
            if (!IsNumeric(budgetInput) || !IsNumeric(costInput))
            {
                MessageBox.Show("Budget and Cost must be valid numbers.", "Format Error");
                return;
            }
            double budget = double.Parse(budgetInput);
            double cost = double.Parse(costInput);
            int importance;
            if (!int.TryParse(Importance.SelectedItem.ToString(), out importance))
            {
                importance = 1;
            }
            string urgency = Urgency.SelectedItem.ToString();
            string riskLevel = RiskLevel.SelectedItem.ToString();
            string affordability = Affordability(budget, cost);
            string priorityResult = ComputePriority(importance, urgency);
            string riskResult = EvaluateRisk(riskLevel);
            string decision = GenerateDecision(affordability, priorityResult, riskResult);
            string explanation = GenerateExplanation(affordability, riskResult, decision);
            DisplayResult(affordability, priorityResult, riskResult, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtBudget.Clear();
            txtEstCost.Clear();
            txtOutput.Clear();
            Importance.ClearSelected();
            Urgency.ClearSelected();
            RiskLevel.ClearSelected();
        }
    }
}
