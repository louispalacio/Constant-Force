using UnityEngine;

public class RocketBooster : MonoBehaviour
{
    private ConstantForce2D constantForce2D;

    void Start()
    {
        // Kukunin ang component na naka-attach sa asset
        constantForce2D = GetComponent<ConstantForce2D>();
    }

    void Update()
    {
        // Kapag pinindot ang Spacebar, maglalapat ng force pataas
        if (Input.GetKey(KeyCode.Space))
        {
            constantForce2D.relativeForce = new Vector2(0, 10f);
        }
        else
        {
            // Huminto ang force kapag binitawan ang pindutan
            constantForce2D.relativeForce = Vector2.zero;
        }
    }
}
