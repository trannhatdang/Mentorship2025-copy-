using System;
using System.Collections.Generic;
using UnityEngine;
namespace CustomTrie
{
	public class Trie<T>
	{
		private TrieNode root;

		public Trie()
		{
			root = new TrieNode();
		}
		// Method to insert a key into the Trie
		public void Insert(string key, T obj) {
		  
		    // Initialize the curr pointer with the root node
		    TrieNode curr = root;

		    // Iterate across the length of the string
		    foreach(char c in key) {
		      
			// Check if the node exists for the current
			// character in the Trie
			if (curr.children[c - 'a'] == null) {
			  
			    // If node for current character does
			    // not exist then make a new node

			    TrieNode newNode = new TrieNode();

			    // Keep the reference for the newly created node
			    curr.children[c - 'a'] = newNode;
			}

			// Move the curr pointer to the newly created node
			curr = curr.children[c - 'a'];
		    }

		    // Mark the end of the word
		    curr.obj = obj;
		}

		public T Search(string key)
		{
			TrieNode curr = root;
			foreach(char c in key)
			{
			    if (curr.children[c - 'a'] == null)
				return default(T);
			    curr = curr.children[c - 'a'];
			}
			return curr.obj;
		}
		    // Method to check if a prefix exists in the Trie
		public bool IsPrefix(string prefix)
		{
			TrieNode curr = root;
			foreach(char c in prefix)
			{
			    if (curr.children[c - 'a'] == null)
				return false;
			    curr = curr.children[c - 'a'];
			}
			return true;
		}
		public List<T> SearchPrefixResults(string prefix)
		{
			TrieNode curr = root;
			foreach(char c in prefix)
			{
			    if(c - 'a' < 0 || c - 'a' >= 26) 
			    {
				    continue;
			    }
			    if(curr.children[c - 'a'] == null)
			    {
				return null;
			    }
			    curr = curr.children[c - 'a'];
			}
			return getWordsDFS(curr);
		}

		List<T> getWordsDFS(TrieNode node)
		{
			List<T> retval = new List<T>();
			foreach(TrieNode child in node.children)
			{
				if(child != null && child.obj != null)
				{
					retval.Add(child.obj);
				}

				if(child != null && child.obj == null)
				{
					retval.AddRange(getWordsDFS(child));
				}
			}
			return retval;
		}

		public class TrieNode
		{
		    public TrieNode[] children = new TrieNode[26];
		    public T obj;
		}
	}
}
