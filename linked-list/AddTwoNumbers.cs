namespace LinkedList;

public class AddTwoNumbersSolution
{
  public static ListNode AddTwoNumbers(ListNode l1, ListNode l2)
  {
    ListNode aux = new ListNode(0);
    ListNode acc = aux;
    int rest = 0;

    while (l1 != null || l2 != null || rest != 0)
    {
      int x = l1 != null ? l1.val : 0;
      int y = l2 != null ? l2.val : 0;

      int sum = x + y + rest;
      rest = (int)Math.Floor(sum / 10d);
      acc.next = new ListNode(sum % 10);
      acc = acc.next;

      if (l1 != null) l1 = l1.next;
      if (l2 != null) l2 = l2.next;
    }

    return aux.next;
  }

  public static ListNode AddTwoNumbers2(ListNode l1, ListNode l2, int carry = 0)
  {
    if (l1 == null && l2 == null && carry == 0)
    {
      return null;
    }

    var val = (l1?.val ?? 0) + (l2?.val ?? 0) + carry;
    return new ListNode(val % 10, AddTwoNumbers2(l1?.next, l2?.next, val / 10));
  }
}