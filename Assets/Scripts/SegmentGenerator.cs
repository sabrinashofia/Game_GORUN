// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// public class SegementGenerator : MonoBehaviour
// {
//     public GameObject segmentMap01;
//     public GameObject segmentMap02;
//     public GameObject segmentMap03;
//     public GameObject segmentMap04;
//     public GameObject segmentMap05;
//     public GameObject segmentMap06;
//     public GameObject segmentMap07;
//     void Start()
//     {
//         StartCoroutine(SegmentGen());
//     }
//     IEnumerator SegmentGen()
//     {
//         yield return new WaitForSeconds(10);
//         segmentMap02.SetActive(true);
//         yield return new WaitForSeconds(10);
//         segmentMap03.SetActive(true);
//     }
// }

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SegmentGenerator : MonoBehaviour
{
    public GameObject[] segment;
    [SerializeField] int zPos = 50;
    [SerializeField] bool creatingSegment = false;
    [SerializeField] int segmentNum;
    void Update()
    {
        if(creatingSegment == false)
        {
            creatingSegment = true;
            StartCoroutine(SegmentGen());
        }      
    }
    IEnumerator SegmentGen()
    {
        segmentNum = Random.Range(0, 3);
        Instantiate(segment[segmentNum], new Vector3(0, 0, zPos), Quaternion.identity);
        zPos += 50;
        yield return new WaitForSeconds(3);
        creatingSegment = false;
    }
}
