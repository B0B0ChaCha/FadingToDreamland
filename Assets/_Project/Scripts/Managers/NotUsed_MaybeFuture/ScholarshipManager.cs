
using UnityEngine;

public class ScholarshipManager : MonoBehaviour
{
    [Header("Scholarship Settings")]
    [SerializeField] private bool eligibleForScholarship;

    [SerializeField] private EquipmentData scholarshipEquipment;

    private void Start()
    {
        GrantScholarship();
    }

    public void GrantScholarship()
    {
        if (!eligibleForScholarship ||
            scholarshipEquipment == null ||
            ProgressionManager.Instance == null)
        {
            return;
        }

        ProgressionManager progression =
            ProgressionManager.Instance;

        if (progression.Data.hasReceivedScholarship)
            return;

        if (progression.OwnsEquipment(
            scholarshipEquipment.equipmentID))
        {
            return;
        }

        progression.Data.ownedEquipment.Add(
            scholarshipEquipment.equipmentID
        );

        progression.Data.hasReceivedScholarship = true;

        progression.SaveProgression();

        Debug.Log(
            "Scholarship received: " +
            scholarshipEquipment.equipmentName
        );
    }
}
