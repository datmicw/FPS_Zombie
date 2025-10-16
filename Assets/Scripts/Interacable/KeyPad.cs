using UnityEngine;

public class KeyPad : Interactable
{
    public Animator doorAnimator;
    private bool isOpen = false; 

    protected override void Interact()
    {
        if (doorAnimator == null)
        {
            Debug.LogWarning("Chưa gán Animator của cửa trong KeyPad!");
            return;
        }

        if (!isOpen) // Chỉ mở nếu cửa đang đóng
        {
            doorAnimator.SetTrigger("Open");
            Debug.Log("Đang mở cửa...");
            isOpen = true;
        }
        else
        {
            Debug.Log("Cửa đã mở, không kích hoạt lại.");
        }
    }
}
