// AionChatServer, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// RemoteH.RegistryHelp
using System;
using Microsoft.Win32;

internal class RegistryHelp
{
	internal static RegistryKey CreateRegistryKey(RegistryKey P_0, string P_1)
	{
		return P_0.CreateSubKey(P_1);
	}

	internal static RegistryKey CreateRegistryKey(RegistryKey P_0, string P_1, string P_2, string P_3)
	{
		RegistryKey registryKey = CreateRegistryKey(P_0, P_1);
		registryKey.SetValue(P_2, P_3);
		return registryKey;
	}

	internal static bool SetRegistryValue(RegistryKey P_0, string P_1, string P_2, string P_3)
	{
		try
		{
			RegistryKey registryKey = P_0.OpenSubKey(P_1, true);
			if (registryKey == null)
			{
				registryKey = CreateRegistryKey(P_0, P_1);
			}
			registryKey.SetValue(P_2, P_3);
			registryKey.Close();
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	internal static bool IsExist(RegistryKey P_0, string P_1, string P_2)
	{
		try
		{
			bool result = false;
			string[] valueNames = P_0.OpenSubKey(P_1, true).GetValueNames();
			for (int i = 0; i < valueNames.Length; i++)
			{
				if (valueNames[i] == P_2)
				{
					return true;
				}
			}
			return result;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
