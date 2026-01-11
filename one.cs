/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    List<long> values = new List<long>();
    public int MaxProduct(TreeNode root) {
        long mod = 1_000_000_007;
        long totalSum = dfs(root);
        long maxProduct = 0;
        foreach(var val in values)
        {
            long product = val * (totalSum - val);
            if(product > maxProduct)
            {
                maxProduct = product;
            }
        }
        return (int)(maxProduct % mod);
    }
    public long dfs(TreeNode node)
    {
        if(node == null) return 0;
        long leftSum = dfs(node.left);
        long rightSum = dfs(node.right);
        long total = leftSum + rightSum + node.val;
        values.Add(total);
        return total;
    }

}