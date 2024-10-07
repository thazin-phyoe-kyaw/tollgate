using System;
using System.Collections.Generic;
using System.Linq;

namespace IV.Utils {
    public static class ObjectUtility {
        //http://technico.qnownow.com/how-copy-properties-one-object-another-c/
        public static void CopyProperties(object objSource, object objDestination, string[] propList = null) {
            //get the list of all properties in the source and destination object
            var sourceProps = objSource.GetType().GetProperties();
            var destProps = objDestination.GetType().GetProperties();

            if (propList != null && propList.Length > 0) {
                sourceProps = sourceProps.Where(p => propList.Contains(p.Name)).ToArray();
                destProps = destProps.Where(p => propList.Contains(p.Name)).ToArray();
            }

            foreach (var sourceProp in sourceProps) {
                foreach (var destProperty in destProps) {
                    //if we find match between source & destination properties name, set
                    //the value to the destination property
                    if (destProperty.Name == sourceProp.Name && destProperty.PropertyType.IsAssignableFrom(sourceProp.PropertyType)) {
                        var sourcePropValue = sourceProp.GetValue(sourceProp, Array.Empty<object>());
                        destProperty.SetValue(destProps, sourcePropValue, Array.Empty<object>());
                        break;
                    }
                }
            }
        }
    }
}
