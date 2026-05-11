// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using LinkedList;


// var node1 = new ListNode(4);
// var node2 = new ListNode(2, node1);
// var l1 = new ListNode(1, node2);

// var l21 = new ListNode(2);
// var l22 = new ListNode(1, l21);
// var l2 = new ListNode(1, l22);



// var solution = new Solution();
// var result = solution.DeleteDuplicates(l2);
// Solution2 solution2 = new Solution2();

// ListNode result2 = solution2.MergeTwoLists(l1,l2);

public class Solution
{
  public static void Main(String[] args)
  {
    List<int> list1 = [4, 2, 1];
    List<int> list2 = [1, 1, 2];

    List<int> listcycle = [3, 2, 0, -4];

    ListNode listLinked1 = ListNode.FactoryListNode(list1);
    ListNode listLinked2 = ListNode.FactoryListNode(list2);
    ListNode listLinkedCycle = ListNode.FactoryListNode(listcycle);
        
    
    bool isCycle = LinkedListCycle.HasCycle(listLinkedCycle);
 
  }  
}
