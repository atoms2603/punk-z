using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Core.Utilities
{
    public static class ExtensionUtilities
    {
        public static bool IsValidUnixSeconds(this long seconds)
        {
            return seconds > 0 && seconds < 32503680000; // year 3000
        }

        public static bool IsValidUnixMilliseconds(this long milliseconds)
        {
            return milliseconds > 0 && milliseconds < 32503680000000; // year 3000
        }
        
        public static long ToUnixSeconds(this DateTime dateTime)
        {
            return (DateTimeOffset.FromFileTime(dateTime.ToFileTimeUtc())).ToUnixTimeSeconds();
        }

        public static DateTime FromUnixSeconds(this long seconds)
        {
            return DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
        }
        
        public static long ToUnixMilliseconds(this DateTime dateTime)
        {
            return (DateTimeOffset.FromFileTime(dateTime.ToFileTimeUtc())).ToUnixTimeMilliseconds();
        }
        
        public static DateTime FromUnixMilliseconds(this long milliseconds)
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).UtcDateTime;
        }
        
        public static bool IsSameDay(this DateTime dateTime1, DateTime dateTime2)
        {
            return dateTime1.Date == dateTime2.Date;
        }

        public static bool IsSameWeek(this DateTime dateTime1, DateTime dateTime2)
        {
            var cal = System.Globalization.DateTimeFormatInfo.CurrentInfo.Calendar;
            var d1 = dateTime1.Date;
            var d2 = dateTime2.Date;
            var week1 = cal.GetWeekOfYear(d1, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            var week2 = cal.GetWeekOfYear(d2, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            return d1.Year == d2.Year && week1 == week2;
        }

        public static bool IsSameMonth(this DateTime dateTime1, DateTime dateTime2)
        {
            return dateTime1.Year == dateTime2.Year && dateTime1.Month == dateTime2.Month;
        }

        public static string ToCountdown(this TimeSpan timeSpan)
        {
            if (timeSpan.TotalDays > 1)
            {
                if (timeSpan.Hours == 0 && timeSpan.Minutes == 0 && timeSpan.Seconds == 0)
                    return string.Format("{0:D1}d",
                        (int)timeSpan.TotalDays);
                if (timeSpan.Minutes == 0 && timeSpan.Seconds == 0)
                    return string.Format("{0:D1}d{1:D1}h",
                        (int)timeSpan.TotalDays,
                        timeSpan.Hours);
                if (timeSpan.Seconds == 0)
                    return string.Format("{0:D1}d{1:D1}h{2:D1}m",
                        (int)timeSpan.TotalDays,
                        timeSpan.Hours,
                        timeSpan.Minutes);
                return string.Format("{0:D1}d{1:D1}h{2:D1}m{3:D1}s",
                    (int)timeSpan.TotalDays,
                    timeSpan.Hours,
                    timeSpan.Minutes,
                    timeSpan.Seconds);
            }
            
            if (timeSpan.TotalHours > 1)
            {
                if (timeSpan.Minutes == 0 && timeSpan.Seconds == 0)
                    return string.Format("{0:D1}h",
                        (int)timeSpan.TotalHours);
                if (timeSpan.Seconds == 0)
                    return string.Format("{0:D1}h{1:D1}m",
                        (int)timeSpan.TotalHours,
                        timeSpan.Minutes);
                return string.Format("{0:D1}h{1:D1}m{2:D1}s",
                    (int)timeSpan.TotalHours,
                    timeSpan.Minutes,
                    timeSpan.Seconds);
            }
            
            if (timeSpan.TotalMinutes > 1)
            {
                if (timeSpan.Seconds == 0)
                    return string.Format("{0:D1}m",
                        (int)timeSpan.TotalMinutes);
                return string.Format("{0:D1}m{1:D1}s",
                    (int)timeSpan.TotalMinutes,
                    timeSpan.Seconds);
            }
            
            return string.Format("{0:D1}s",
                (int)timeSpan.TotalSeconds);
        }

        public static string ToCountdown(this long timeSpanSeconds) =>
            TimeSpan.FromSeconds(timeSpanSeconds).ToCountdown();
        
        public static T AddFlag<T>(this T value, T flag) where T : Enum
        {
            var intValue = Convert.ToInt64(value);
            var intFlag = Convert.ToInt64(flag);
            return (T)Enum.ToObject(typeof(T), intValue | intFlag);
        }
    
        public static T RemoveFlag<T>(this T value, T flag) where T : Enum
        {
            var intValue = Convert.ToInt64(value);
            var intFlag = Convert.ToInt64(flag);
            return (T)Enum.ToObject(typeof(T), intValue & ~intFlag);
        }
        
        public static bool HasFlag<T>(this T value, T flag) where T : Enum
        {
            var intValue = Convert.ToInt64(value);
            var intFlag = Convert.ToInt64(flag);
            return (intValue & intFlag) == intFlag;
        }

        public static T Random<T>(this IEnumerable<T> enumerable)
        {
            var array = enumerable as T[] ?? enumerable.ToArray();
            var targetIndex = UnityEngine.Random.Range(0, array.Count());
            return array.ElementAt(targetIndex);
        }

        public static T RandomIndex<T>(this IEnumerable<T> enumerable)
        {
            var array = enumerable as T[] ?? enumerable.ToArray();
            var targetIndex = UnityEngine.Random.Range(0, array.Count());
            return array[targetIndex];
        }

        public static T Random<T>(this IEnumerable<T> enumerable, Func<T, float> getWeight)
        {
            var array = enumerable as T[] ?? enumerable.ToArray();
            var totalWeight = array.Sum(getWeight);
            var randomValue = UnityEngine.Random.Range(0f, totalWeight);
            float cumulativeWeight = 0f;

            foreach (var item in array)
            {
                cumulativeWeight += getWeight(item);
                if (randomValue <= cumulativeWeight)
                {
                    return item;
                }
            }

            return default;
        }

        public static int RandomIndex<T>(this IEnumerable<T> enumerable, Func<T, float> getWeight)
        {
            var array = enumerable as T[] ?? enumerable.ToArray();
            var totalWeight = array.Sum(getWeight);
            var randomValue = UnityEngine.Random.Range(0f, totalWeight);
            float cumulativeWeight = 0f;

            for (int i = 0; i < array.Length; i++)
            {
                cumulativeWeight += getWeight(array[i]);
                if (randomValue <= cumulativeWeight)
                {
                    return i;
                }
            }

            return -1;
        }
        
        // T is the type of component you are looking for (e.g., Rigidbody, CanvasGroup).
        public static T GetFarthestComponentInParent<T>(this Component startingObject) where T : Component
        {
            // 1. Initialize result to null. This will hold the farthest component found so far.
            T farthestComponent = null;

            // 2. Start the traversal from the starting object's transform.
            Transform currentTransform = startingObject.transform;

            // Loop as long as the current transform is not null (i.e., we haven't reached the scene root).
            while (currentTransform != null)
            {
                // 3. Check for the component on the current GameObject/Parent.
                // We use GetComponent on the current transform's GameObject.
                T component = currentTransform.GetComponent<T>();

                // 4. If a component is found, update our result.
                // Since we are traversing from nearest (caller) to farthest (root),
                // the last component we find will be the farthest one.
                if (component != null)
                {
                    farthestComponent = component;
                }

                // 5. Move up to the next parent in the hierarchy.
                currentTransform = currentTransform.parent;
            }

            // 6. Return the last (farthest) component found.
            return farthestComponent;
        }

        public static Bounds GetBoundsRecursive(this Transform targetElement)
        {
            var thisRenderer = targetElement.GetComponent<Renderer>();
            var childRenderers = targetElement.GetComponentsInChildren<Renderer>();
            
            Bounds combinedBounds;
            if (thisRenderer != null)
            {
                combinedBounds = thisRenderer.bounds;
            }
            else if (childRenderers.Length > 0)
            {
                combinedBounds = childRenderers[0].bounds;
            }
            else
            {
                combinedBounds = new Bounds(targetElement.position, Vector3.zero);
            }
            
            foreach (var renderer in childRenderers)
            {
                combinedBounds.Encapsulate(renderer.bounds);
            }
            
            return combinedBounds;
        }

        public static Camera GetRenderCamera(this Transform transform)
        {
            if (transform is RectTransform rectTransform)
            {
                var canvas = rectTransform.GetFarthestComponentInParent<Canvas>();
                if (canvas != null)
                {
                    return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                }
            }
            else
            {
                var bounds = transform.GetBoundsRecursive();
                var transformLayer = transform.gameObject.layer;
                var cameras = Camera.allCameras;
                Camera bestCamera = null;
                foreach (var cam in cameras)
                {
                    if ((cam.cullingMask & (1 << transformLayer)) != 0)
                    {
                        if (bestCamera == null)
                        {
                            bestCamera = cam;
                            continue;
                        }

                        // Skip if camera cannot see the object
                        var toObject = transform.position - cam.transform.position;
                        if (Vector3.Dot(cam.transform.forward, toObject) < 0)
                            continue;

                        if (cam.orthographic)
                        {
                            // Skip if object bounds are outside orthographic size
                            var camHeight = cam.orthographicSize * 2;
                            var camWidth = camHeight * cam.aspect;
                            var camBounds = new Bounds(cam.transform.position + cam.transform.forward * (bounds.center - cam.transform.position).magnitude,
                                new Vector3(camWidth, camHeight, 1000f));
                            if (!camBounds.Intersects(bounds))
                                continue;
                        }
                        else
                        {
                            // Skip if object bounds are outside camera frustum
                            var planes = GeometryUtility.CalculateFrustumPlanes(cam);
                            if (!GeometryUtility.TestPlanesAABB(planes, bounds))
                                continue;
                        }
                        
                        var distanceToCamera = Vector3.Distance(cam.transform.position, bounds.center);
                        var bestDistanceToCamera = Vector3.Distance(bestCamera.transform.position, bounds.center);
                        if (distanceToCamera < bestDistanceToCamera)
                        {
                            bestCamera = cam;
                        }
                    }
                }
                
                if (bestCamera != null)
                    return bestCamera;
            }
            
            return Camera.main;
        }
    }
}