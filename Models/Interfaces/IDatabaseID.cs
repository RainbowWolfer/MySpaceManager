using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySpaceManager.Models.Interfaces {
	public interface IDatabaseID<T> {
		T GetDatabaseID();
	}
}
