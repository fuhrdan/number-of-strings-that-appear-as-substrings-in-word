//*****************************************************************************
//** 1967. Number of Strings That Appear as Substrings in Word      leetcode **
//*****************************************************************************

int numOfStrings(char** patterns, int patternsSize, char* word)
{
    int retVal = 0;

    for(int i = 0; i < patternsSize; i++)
    {
        if(strstr(word, patterns[i]) != NULL)
        {
            retVal++;
        }
    }

    return retVal;
}