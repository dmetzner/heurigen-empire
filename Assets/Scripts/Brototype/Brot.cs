using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brot 
{
    public Sprite sprite;
    public int WorkEffort;
    public float Cost;
    public float Price;
    public List<ingredients> Ingredients;
    public string Name;
    // Start is called before the first frame update
    void Start()
    {

    }
    public Brot(){
        sprite = null;
        WorkEffort = 0;
        Cost = 0;
        Price = 0;
        Ingredients = null;
        Name = "Nix";
    }
    public Brot GetBrot()
    {
        return this;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public Sprite GetSprite()
    {
        return sprite;
    }
    public string GetName()
    {
        return Name;
    }
    public string GetThumbnailName()
    {
        return Name + ".png";
    }
    public string GetSaveName()
    {
        return Name + ".brot";
    }
}
