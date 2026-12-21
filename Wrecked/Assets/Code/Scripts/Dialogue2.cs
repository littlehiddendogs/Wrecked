using UnityEngine;
using TMPro;
using System.Collections; //for textmeshpro

public class Dialogue2 : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] sentence;
    public float textSpeed;

    //GameObject goToScript = GameObject.Find("goGetObject");
    //Dialogue1 dialogue1 = goToScript.GetComponent <Dialogue1>();
    //bool firstChatComplete = Dialogue1.firstChatComplete;

    public GameObject goToScript;
    //Dialogue1 dialogue1 = goToScript.GetComponent<Dialogue1>().firstChatComplete;
    bool readyToChat = false;

    


    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComponent.text = string.Empty;
        if (readyToChat)
        {
            StartDialogue();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        readyToChat = goToScript.GetComponent<Dialogue1>().firstChatComplete;
        //Debug.Log(readyToChat);
        print(readyToChat);

        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text == sentence[index])
            {
                NextSentence();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = sentence[index]; 
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        StartCoroutine(characterTalks());
    }

    //coroutine
    IEnumerator characterTalks()
    {
        foreach (char c in sentence[index].ToCharArray()) //turns the sentence into an array of characters
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextSentence()
    {
        if (index < sentence.Length - 1) //minus one for array
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(characterTalks());
        }
        else
        {
            gameObject.SetActive(false); //no more dialogue
        }
    }
}
