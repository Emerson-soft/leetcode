namespace LinkedList;

public class LinkedListCycle
{
  public static bool HasCycle(ListNode head)
  {
    ListNode slow = head;
    ListNode fast = head;

    while (slow != null && fast?.next != null)
    {
      slow = slow.next;
      fast = fast.next.next;

      if (slow == fast) return true;
    }
    return false;
  }
}

